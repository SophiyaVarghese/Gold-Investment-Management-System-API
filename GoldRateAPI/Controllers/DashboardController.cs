using GoldRateAPI.Data;
using GoldRateAPI.DTOs;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public DashboardController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ─────────────────────────────────────────────────
        // Helper 1 — Get today's gold rate
        // ─────────────────────────────────────────────────
        private async Task<GoldRate?> GetTodayGoldRate()
        {
            var today = DateTime.UtcNow.Date;
            return await _context.GoldRates.FirstOrDefaultAsync(g => g.RateDate == today);
        }

        // ─────────────────────────────────────────────────
        // Helper 2 — Check investment window (IST 8AM-12AM)
        // ─────────────────────────────────────────────────
        private bool IsInvestmentWindowOpen()
        {
            var istOffset = TimeSpan.FromHours(5.5);
            var nowIst = DateTime.UtcNow.Add(istOffset);
            return nowIst.Hour >= 8;
        }

        // ─────────────────────────────────────────────────
        // Helper 3 — Get dashboard status + message
        // ─────────────────────────────────────────────────
        private async Task<(string status, string message)> GetDashboardStatus(string userId, ApplicationUser user)
        {
            var maturedPurchase = await _context.Purchases.FirstOrDefaultAsync(p =>
                    p.CustomerId == userId &&
                    p.Status == "Active" &&
                    p.MaturityDate.Date <= DateTime.UtcNow.Date);

            bool hasAnyPurchase = await _context.Purchases.AnyAsync(p => p.CustomerId == userId);

            var lastRedeemed = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.Status == "Redeemed")
                .OrderByDescending(p => p.RedeemedAt)
                .FirstOrDefaultAsync();

            var istOffset = TimeSpan.FromHours(5.5);
            var nowIst = DateTime.UtcNow.Add(istOffset);
            bool isWindowOpen = nowIst.Hour >= 8;

            if (maturedPurchase != null)
                return (
                    "Matured",
                    "🎉 Your scheme has matured! You have " +
                    $"{maturedPurchase.GoldGrams:F4}g of gold ready " +
                    "to collect. Please claim your gold now."
                );

            if (!hasAnyPurchase)
                return (
                    "NotStarted",
                    "✨ Start your gold investment journey today! " +
                    "Make your first investment of ₹5,000 or more " +
                    "to begin accumulating gold at today's locked rate."
                );

            if (lastRedeemed != null && !user.IsSchemeActive)
                return (
                    "Redeemed",
                    $"✅ Congratulations! You have successfully " +
                    $"purchased your locked gold of " +
                    $"{lastRedeemed.GoldGrams:F4} grams, " +
                    $"accumulated over 11 months. " +
                    $"Would you like to start a new investment cycle?"
                );

            if (!isWindowOpen)
                return (
                    "WindowClosed",
                    $"⏰ Investment window is currently closed. " +
                    $"Investments are accepted between 8:00 AM and " +
                    $"12:00 AM midnight IST. " +
                    $"Current time: {nowIst:hh:mm tt} IST. " +
                    $"Please come back after 8:00 AM."
                );

            return (
                "Active",
                "💛 Welcome back! Your gold investment is growing. " +
                "Keep investing to maximize your gold accumulation."
            );
        }

        // ─────────────────────────────────────────────────
        // Helper 4 — Get paginated own purchases
        // ─────────────────────────────────────────────────
        private async Task<PagedResultDTO<OwnPurchaseRowDTO>> GetOwnPurchases(string userId, int cycleNo,int page, int pageSize)
        {
            var query = _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.CycleNumber == cycleNo)
                .OrderByDescending(p => p.PurchaseDate);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new OwnPurchaseRowDTO
                {
                    PurchaseId = p.Id,
                    PurchaseDate = p.PurchaseDate,
                    AmountPaid = p.AmountPaid,
                    GoldGrams = p.GoldGrams,
                    MaturityDate = p.MaturityDate,
                    Status = p.Status
                })
                .ToListAsync();

            return new PagedResultDTO<OwnPurchaseRowDTO>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        // ─────────────────────────────────────────────────
        // Helper 5 — Get purchase ledger with gain/loss
        // ─────────────────────────────────────────────────
        private async Task<PagedResultDTO<PurchaseLedgerItemDTO>> GetPurchaseLedger(string userId, int cycleNo,decimal currentRatePerGram, int page, int pageSize)
        {
            var query = _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.CycleNumber == cycleNo)
                .OrderByDescending(p => p.PurchaseDate);

            var totalCount = await query.CountAsync();

            var purchases = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var ledgerItems = new List<PurchaseLedgerItemDTO>();
            foreach (var purchase in purchases)
            {
                var rateAtPurchase = await _context.GoldRates.FirstOrDefaultAsync(g => g.Id == purchase.GoldRateId);

                var ratePerGram = rateAtPurchase?.RatePerGram
                                  ?? currentRatePerGram;
                var currentValue = Math.Round(
                    purchase.GoldGrams * currentRatePerGram, 2);
                var gainOrLoss = Math.Round(
                    currentValue - purchase.AmountPaid, 2);

                ledgerItems.Add(new PurchaseLedgerItemDTO
                {
                    PurchaseId = purchase.Id,
                    PurchaseDate = purchase.PurchaseDate,
                    AmountPaid = purchase.AmountPaid,
                    GoldGrams = purchase.GoldGrams,
                    RateAtPurchase = ratePerGram,
                    CurrentRate = currentRatePerGram,
                    CurrentValue = currentValue,
                    GainOrLoss = gainOrLoss,
                    MaturityDate = purchase.MaturityDate,
                    Status = purchase.Status
                });
            }

            return new PagedResultDTO<PurchaseLedgerItemDTO>
            {
                Items = ledgerItems,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        // ─────────────────────────────────────────────────
        // Helper 6 — Get GoldRateHeaderDTO
        // ─────────────────────────────────────────────────
        private GoldRateHeaderDTO ToGoldRateHeader(GoldRate rate)
        {
            return new GoldRateHeaderDTO
            {
                RatePerGram = rate.RatePerGram,
                RatePerPavan = rate.RatePerGram * 8,
                RateDate = rate.RateDate
            };
        }

        // ─────────────────────────────────────────────────
        // Helper 7 — Get current cycle number
        // ─────────────────────────────────────────────────
        private async Task<int> GetCurrentCycleNumber(string userId)
        {
            return await _context.Purchases
                .Where(p => p.CustomerId == userId)
                .MaxAsync(p => (int?)p.CycleNumber) ?? 1;
        }

        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var now = DateTime.UtcNow;
            var today = now.Date;

            

            var customers = await _userManager.GetUsersInRoleAsync("Customer");
            var bdoUsers = await _userManager.GetUsersInRoleAsync("BDO");
            var bdmUsers = await _userManager.GetUsersInRoleAsync("BDM");

            

            var activeCustomerCount = customers.Count(u => u.IsActive);
            var inactiveCustomerCount = customers.Count(u => !u.IsActive);

            var activeBdos = bdoUsers.Count(u => u.IsActive);
            var inactiveBdos = bdoUsers.Count(u => !u.IsActive);

            var activeBdms = bdmUsers.Count(u => u.IsActive);
            var inactiveBdms = bdmUsers.Count(u => !u.IsActive);

            

            var totalAmountTurnover = await _context.Purchases.SumAsync(p => p.AmountPaid);
            var totalGoldTurnover = await _context.Purchases.SumAsync(p => p.GoldGrams);

           

            var totalCommission = await _context.Commissions.SumAsync(a => a.Amount);

            
            var todayGoldRate = await _context.GoldRates.FirstOrDefaultAsync(g => g.RateDate == today);

           

            var thisMonthBonuses = await _context.PerformanceBonuses
                                    .Where(p => p.Month == now.Month && p.Year == now.Year)
                                    .ToListAsync();

            

            var bonusDto = new List<PerformanceBonusDTO>();
            foreach (var bonus in thisMonthBonuses)
            {
                var bdm = await _userManager.FindByIdAsync(bonus.BdmUserId); 

                
                bonusDto.Add( 
                    new PerformanceBonusDTO
                    {
                        BdmName = bdm?.FullName ?? "Unknown",
                        BdmEmployeeId = bdm?.EmployeeId ?? "Unknown",
                        TotalTeamBusiness = bonus.TotalTeamBusiness,
                        BonusAmount = bonus.BonusAmount,
                        Month = bonus.Month,
                        Year = bonus.Year
                    });                   
            }

            

            return Ok(new AdminDashboardDTO
            {
                TotalAmountTurnover = totalAmountTurnover,
                TotalGoldTurnover = totalGoldTurnover,
                TotalCommissionsGiven = totalCommission,
                ActiveBdmCount = activeBdms,
                InactiveBdmCount = inactiveBdms,
                ActiveBdoCount = activeBdos,
                InactiveBdoCount = inactiveBdos,
                ActiveCustomerCount = activeCustomerCount,
                InactiveCustomerCount = inactiveCustomerCount,

                TodayGoldRate = todayGoldRate == null ? null
                                    : new GoldRateHeaderDTO
                                    {
                                        RatePerGram = todayGoldRate.RatePerGram,
                                        RatePerPavan = todayGoldRate.RatePerGram * 8,
                                        RateDate = todayGoldRate.RateDate
                                    },
                PerformanceBonusesThisMonth = bonusDto
            });

        }

       
        private async Task<CustomerDashboardDTO> BuildCustomerDashboard(string userId, ApplicationUser user,int page, int pageSize, bool isReadOnly = false)
        {
            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null) return null!;

            var cycleNo = await GetCurrentCycleNumber(userId);
            bool isWindowOpen = isReadOnly
                ? false   
                : IsInvestmentWindowOpen();

            var (dashboardStatus, dashboardMessage) = await GetDashboardStatus(userId, user);

            var bdo = await _userManager .FindByIdAsync(user.CreatedByUserId);

            var totalAmountPaid = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.CycleNumber == cycleNo
                         && p.Status != "Redeemed")
                .SumAsync(p => p.AmountPaid);

            var totalGoldGrams = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.CycleNumber == cycleNo
                         && p.Status != "Redeemed")
                .SumAsync(p => p.GoldGrams);

            var currentTotalValue = Math.Round(totalGoldGrams * todayGoldRate.RatePerGram, 2);
            var totalGainOrLoss = Math.Round(currentTotalValue - totalAmountPaid, 2);

            var ownTransactions = await GetOwnPurchases(userId, cycleNo, page, pageSize);

            var purchaseLedger = await GetPurchaseLedger(userId, cycleNo, todayGoldRate.RatePerGram,page, pageSize);

            return new CustomerDashboardDTO
            {
                FullName = user.FullName,
                CustomerId = user.CustomerId,
                BdoName = bdo?.FullName ?? "Not assigned",
                TodayGoldRate = ToGoldRateHeader(todayGoldRate),
                TotalAmountPaid = totalAmountPaid,
                TotalGoldGrams = totalGoldGrams,
                CurrentTotalValue = currentTotalValue,
                TotalGainOrLoss = totalGainOrLoss,
                DashboardStatus = dashboardStatus,
                DashboardMessage = dashboardMessage,
                IsInvestmentWindowOpen = isWindowOpen,
                OwnTransactions = ownTransactions,
                PurchaseLedger = purchaseLedger
            };
        }

        [HttpGet("customer-dashboard")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerDashboard([FromQuery] int page = 1,[FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });
            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin."
                });

            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

            
            var dashboard = await BuildCustomerDashboard(
                userId!, user, page, pageSize, isReadOnly: false);

            return Ok(dashboard);
        }

        private async Task<BdoDashboardDTO> BuildBdoDashboard(string userId, ApplicationUser user, int page, int pageSize, bool isReadOnly = false)
        {
            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null) return null!;

            var cycleNo = await GetCurrentCycleNumber(userId);
            bool isWindowOpen = isReadOnly
                ? false
                : IsInvestmentWindowOpen();

            var (dashboardStatus, dashboardMessage) = await GetDashboardStatus(userId, user);

            var bdm = await _userManager.FindByIdAsync(user.CreatedByUserId);

            var totalCommissionEarned = await _context.WalletTransactions
                .Where(w => w.UserId == userId && w.Type == "Credit")
                .SumAsync(w => w.Amount);

            var ownGoldPurchased = await _context.Purchases
                .Where(p => p.CustomerId == userId)
                .SumAsync(p => p.GoldGrams);

            var customerIds = await _context.Users
                .Where(u => u.CreatedByUserId == userId)
                .Select(u => u.Id)
                .ToListAsync();

            var totalCustomerGoldPurchased = await _context.Purchases
                .Where(p => customerIds.Contains(p.CustomerId))
                .SumAsync(p => p.GoldGrams);

            var ownTransactions = await GetOwnPurchases(userId, cycleNo, page, pageSize);

            var totalCustomerCount = await _context.Users.CountAsync(u => u.CreatedByUserId == userId);

            var customerList = await _context.Users
                .Where(u => u.CreatedByUserId == userId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var customerListDto = new List<TeamMemberDTO>();
            foreach (var customer in customerList)
            {
                var totalGold = await _context.Purchases
                    .Where(p => p.CustomerId == customer.Id)
                    .SumAsync(p => p.GoldGrams);
                var totalAmount = await _context.Purchases
                    .Where(p => p.CustomerId == customer.Id)
                    .SumAsync(p => p.AmountPaid);

                customerListDto.Add(new TeamMemberDTO
                {
                    UserId = customer.Id,
                    FullName = customer.FullName,
                    Phone = customer.Phone,
                    EmployeeOrCustomerId = customer.CustomerId,
                    TotalGoldPurchased = totalGold,
                    TotalAmountPaid = totalAmount
                });
            }

            return new BdoDashboardDTO
            {
                FullName = user.FullName,
                EmployeeId = user.EmployeeId,
                BdmName = bdm?.FullName ?? "Not Assigned",
                TodayGoldRate = ToGoldRateHeader(todayGoldRate),
                TotalCommissionEarned = totalCommissionEarned,
                CurrentWalletBalance = user.WalletBalance,
                OwnGoldPurchased = ownGoldPurchased,
                TotalCustomerGoldPurchased = totalCustomerGoldPurchased,
                DashboardStatus = dashboardStatus,
                DashboardMessage = dashboardMessage,
                IsInvestmentWindowOpen = isWindowOpen,
                OwnTransactions = ownTransactions,
                Customers = new PagedResultDTO<TeamMemberDTO>
                {
                    Items = customerListDto,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCustomerCount
                }
            };
        }

        [HttpGet("bdo-dashboard")]
        [Authorize(Roles = "BDO")]
        public async Task<IActionResult> GetBdoDashboard([FromQuery] int page = 1,[FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });
            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin."
                });

            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

           
            var dashboard = await BuildBdoDashboard(
                userId!, user, page, pageSize, isReadOnly: false);

            return Ok(dashboard);
        }

        private async Task<BdmDashboardDTO> BuildBdmDashboard(string userId, ApplicationUser user,int page, int pageSize, bool isReadOnly = false)
        {
            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null) return null!;

            var cycleNo = await GetCurrentCycleNumber(userId);
            bool isWindowOpen = isReadOnly
                ? false
                : IsInvestmentWindowOpen();

            var (dashboardStatus, dashboardMessage) =
                await GetDashboardStatus(userId, user);

            var now = DateTime.UtcNow;

            
            var totalCommissionEarned = await _context.WalletTransactions
                .Where(w => w.UserId == userId && w.Type == "Credit")
                .SumAsync(w => w.Amount);

            
            var performanceBonusThisMonth = await _context.PerformanceBonuses
                .Where(p => p.BdmUserId == userId
                         && p.Month == now.Month
                         && p.Year == now.Year)
                .SumAsync(p => p.BonusAmount);

            
            var ownGoldPurchased = await _context.Purchases
                .Where(p => p.CustomerId == userId)
                .SumAsync(p => p.GoldGrams);

            
            var bdoIds = await _context.Users
                .Where(p => p.CreatedByUserId == userId)
                .Select(p => p.Id)
                .ToListAsync();

            
            var totalBdosGoldPurchased = await _context.Purchases
                .Where(p => bdoIds.Contains(p.CustomerId))
                .SumAsync(p => p.GoldGrams);

            
            var customerIds = await _context.Users
                .Where(u => bdoIds.Contains(u.CreatedByUserId))
                .Select(u => u.Id)
                .ToListAsync();

            
            var totalCustomerGoldPurchased = await _context.Purchases
                .Where(p => customerIds.Contains(p.CustomerId))
                .SumAsync(p => p.GoldGrams);

            
            var ownTransactions = await GetOwnPurchases(userId, cycleNo, page, pageSize);

            
            var totalBdoCount = await _context.Users.CountAsync(p => p.CreatedByUserId == userId);

            var bdoList = await _context.Users
                .Where(p => p.CreatedByUserId == userId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var bdoListDto = new List<TeamMemberDTO>();
            foreach (var bdo in bdoList)
            {
                var totalGold = await _context.Purchases
                    .Where(p => p.CustomerId == bdo.Id)
                    .SumAsync(p => p.GoldGrams);

                var totalAmount = await _context.Purchases
                    .Where(p => p.CustomerId == bdo.Id)
                    .SumAsync(p => p.AmountPaid);

                bdoListDto.Add(new TeamMemberDTO
                {
                    UserId = bdo.Id,
                    FullName = bdo.FullName,
                    Phone = bdo.Phone,
                    EmployeeOrCustomerId = bdo.EmployeeId,
                    TotalGoldPurchased = totalGold,
                    TotalAmountPaid = totalAmount
                });
            }

            return new BdmDashboardDTO
            {
                FullName = user.FullName,
                EmployeeId = user.EmployeeId,
                TodayGoldRate = ToGoldRateHeader(todayGoldRate),
                TotalCommissionEarned = totalCommissionEarned,
                CurrentWalletBalance = user.WalletBalance,
                PerformanceBonusThisMonth = performanceBonusThisMonth,
                OwnGoldPurchased = ownGoldPurchased,
                TotalTeamGoldPurchased = ownGoldPurchased
                                       + totalBdosGoldPurchased
                                       + totalCustomerGoldPurchased,
                DashboardStatus = dashboardStatus,
                DashboardMessage = dashboardMessage,
                IsInvestmentWindowOpen = isWindowOpen,
                OwnTransactions = ownTransactions,
                Bdos = new PagedResultDTO<TeamMemberDTO>
                {
                    Items = bdoListDto,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalBdoCount
                }
            };
        }
        
        [HttpGet("bdm-dashboard")]
        [Authorize(Roles = "BDM")]
        public async Task<IActionResult> GetBdmDashboard([FromQuery] int page = 1,[FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager                                                             .FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });
            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin."
                });

            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

            var dashboard = await BuildBdmDashboard(
                userId!, user, page, pageSize, isReadOnly: false);

            return Ok(dashboard);
        }

        [HttpGet("customer/{userId}")]
        [Authorize(Roles = "BDO,Admin")]
        public async Task<IActionResult> GetCustomerById(string userId,[FromQuery] int page = 1,[FromQuery] int pageSize = 10)
        {
            
            var customer = await _userManager.FindByIdAsync(userId);
            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            if (!customer.IsActive)
                return BadRequest(new
                {
                    message = "This account is deactivated."
                });

            var requestingUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;
            var requestingUserRoles = User.FindAll(
                ClaimTypes.Role).Select(c => c.Value).ToList();

            if (requestingUserRoles.Contains("BDO"))
            {
                
                if (customer.CreatedByUserId != requestingUserId)
                    return BadRequest(new
                    {
                        message = "You can only view your own customers."
                    });
            }
            

            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

            
            var dashboard = await BuildCustomerDashboard(
                userId, customer, page, pageSize, isReadOnly: true);

            return Ok(dashboard);
        }

        [HttpGet("bdo/{userId}")]
        [Authorize(Roles = "BDM,Admin")]
        public async Task<IActionResult> GetBdoById(string userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var bdo = await _userManager.FindByIdAsync(userId);
            if (bdo == null)
                return NotFound(new { message = "BDO not found" });

            if (!bdo.IsActive)
                return BadRequest(new
                {
                    message = "This account is deactivated."
                });

            
            var requestingUserId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;
            var requestingUserRoles = User.FindAll(
                ClaimTypes.Role).Select(c => c.Value).ToList();

            if (requestingUserRoles.Contains("BDM"))
            {
                if (bdo.CreatedByUserId != requestingUserId)
                    return BadRequest(new
                    {
                        message = "You can only view your own BDOs."
                    });
            }

            var todayGoldRate = await GetTodayGoldRate();
            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

            
            var dashboard = await BuildBdoDashboard(
                userId, bdo, page, pageSize, isReadOnly: true);

            return Ok(dashboard);
        }

        [HttpGet("report")]
        [Authorize(Roles = "BDM,Admin,BDO")]
        public async Task<IActionResult> GetReport([FromQuery] DateTime startDate,[FromQuery] DateTime endDate,[FromQuery] string groupBy = "daily")
        {
            if (startDate > endDate)
                return BadRequest(new
                {
                    message = "Start date must be before end date"
                });

            var requestingUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var requestingUserRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

           
            var relevantIds = new List<string>();

            if (requestingUserRoles.Contains("BDO"))
            {
                var bdoUser = await _userManager.FindByIdAsync(requestingUserId!);
                if (bdoUser == null)
                    return BadRequest(new { message = "User not found" });

                
                var customerIds = await _context.Users
                    .Where(u => u.CreatedByUserId == bdoUser.Id)
                    .Select(u => u.Id)
                    .ToListAsync();

                relevantIds.Add(bdoUser.Id);       
                relevantIds.AddRange(customerIds); 
            }
            else if (requestingUserRoles.Contains("BDM"))
            {
                var bdmUser = await _userManager.FindByIdAsync(requestingUserId!);
                if (bdmUser == null)
                    return BadRequest(new { message = "User not found" });

                
                var bdoIds = await _context.Users
                    .Where(u => u.CreatedByUserId == bdmUser.Id)
                    .Select(u => u.Id)
                    .ToListAsync();

                var customerIds = await _context.Users
                    .Where(u => bdoIds.Contains(u.CreatedByUserId))
                    .Select(u => u.Id)
                    .ToListAsync();

                relevantIds.Add(bdmUser.Id);       
                relevantIds.AddRange(bdoIds);       
                relevantIds.AddRange(customerIds);  
            }
            else
            {
               
                relevantIds = await _context.Users
                    .Select(u => u.Id)
                    .ToListAsync();
            }

            
            var purchases = await _context.Purchases
                .Where(p => relevantIds.Contains(p.CustomerId)
                         && p.PurchaseDate >= startDate
                         && p.PurchaseDate <= endDate)
                .ToListAsync();

            
            List<ReportBreakdownItemDTO> breakdown;

            switch (groupBy.ToLower())
            {
                case "daily":
                    breakdown = purchases
                        .GroupBy(p => p.PurchaseDate.Date)
                        .OrderBy(g => g.Key)
                        .Select(g => new ReportBreakdownItemDTO
                        {
                            Label = g.Key.ToString("dd-MMM-yyyy"),
                            TotalAmount = g.Sum(p => p.AmountPaid),
                            TotalGold = g.Sum(p => p.GoldGrams),
                            TotalTransactions = g.Count()
                        }).ToList();
                    break;

                case "customer":
                    
                    var customerPurchases = purchases
                        .GroupBy(p => p.CustomerId)
                        .ToList();

                    breakdown = new List<ReportBreakdownItemDTO>();
                    foreach (var group in customerPurchases)
                    {
                        var customer = await _userManager.FindByIdAsync(group.Key);
                        breakdown.Add(new ReportBreakdownItemDTO
                        {
                            Label = customer?.FullName ?? group.Key,
                            TotalAmount = group.Sum(p => p.AmountPaid),
                            TotalGold = group.Sum(p => p.GoldGrams),
                            TotalTransactions = group.Count()
                        });
                    }
                    break;

                case "bdo":
                    
                    breakdown = new List<ReportBreakdownItemDTO>();
                    var bdoGroups = new Dictionary<string,
                        (string name, decimal amount, decimal gold, int count)>();

                    foreach (var purchase in purchases)
                    {
                        var purchaser = await _userManager.FindByIdAsync(purchase.CustomerId);
                        if (purchaser == null) continue;

                        
                        string bdoId;
                        string bdoName;

                        var purchaserRoles = await _userManager.GetRolesAsync(purchaser);
                        var purchaserRole = purchaserRoles.FirstOrDefault();

                        if (purchaserRole == "Customer")
                        {
                            var bdo = await _userManager.FindByIdAsync(purchaser.CreatedByUserId);
                            bdoId = bdo?.Id ?? "Unknown";
                            bdoName = bdo?.FullName ?? "Unknown";
                        }
                        else if (purchaserRole == "BDO")
                        {
                            bdoId = purchaser.Id;
                            bdoName = purchaser.FullName;
                        }
                        else continue;

                        if (bdoGroups.ContainsKey(bdoId))
                        {
                            var existing = bdoGroups[bdoId];
                            bdoGroups[bdoId] = (
                                existing.name,
                                existing.amount + purchase.AmountPaid,
                                existing.gold + purchase.GoldGrams,
                                existing.count + 1
                            );
                        }
                        else
                        {
                            bdoGroups[bdoId] = (
                                bdoName,
                                purchase.AmountPaid,
                                purchase.GoldGrams,
                                1
                            );
                        }
                    }

                    breakdown = bdoGroups.Values
                        .Select(g => new ReportBreakdownItemDTO
                        {
                            Label = g.name,
                            TotalAmount = g.amount,
                            TotalGold = g.gold,
                            TotalTransactions = g.count
                        }).ToList();
                    break;

                case "bdm":
                    
                    breakdown = new List<ReportBreakdownItemDTO>();
                    var bdmGroups = new Dictionary<string,
                        (string name, decimal amount, decimal gold, int count)>();

                    foreach (var purchase in purchases)
                    {
                        var purchaser = await _userManager.FindByIdAsync(purchase.CustomerId);
                        if (purchaser == null) continue;

                        var purchaserRoles = await _userManager.GetRolesAsync(purchaser);
                        var purchaserRole = purchaserRoles.FirstOrDefault();

                        string bdmId;
                        string bdmName;

                        if (purchaserRole == "Customer")
                        {
                            var bdo = await _userManager.FindByIdAsync(purchaser.CreatedByUserId);
                            var bdm = bdo != null
                                ? await _userManager.FindByIdAsync(bdo.CreatedByUserId)
                                : null;
                            bdmId = bdm?.Id ?? "Unknown";
                            bdmName = bdm?.FullName ?? "Unknown";
                        }
                        else if (purchaserRole == "BDO")
                        {
                            var bdm = await _userManager.FindByIdAsync(purchaser.CreatedByUserId);
                            bdmId = bdm?.Id ?? "Unknown";
                            bdmName = bdm?.FullName ?? "Unknown";
                        }
                        else if (purchaserRole == "BDM")
                        {
                            bdmId = purchaser.Id;
                            bdmName = purchaser.FullName;
                        }
                        else continue;

                        if (bdmGroups.ContainsKey(bdmId))
                        {
                            var existing = bdmGroups[bdmId];
                            bdmGroups[bdmId] = (
                                existing.name,
                                existing.amount + purchase.AmountPaid,
                                existing.gold + purchase.GoldGrams,
                                existing.count + 1
                            );
                        }
                        else
                        {
                            bdmGroups[bdmId] = (
                                bdmName,
                                purchase.AmountPaid,
                                purchase.GoldGrams,
                                1
                            );
                        }
                    }

                    breakdown = bdmGroups.Values
                        .Select(g => new ReportBreakdownItemDTO
                        {
                            Label = g.name,
                            TotalAmount = g.amount,
                            TotalGold = g.gold,
                            TotalTransactions = g.count
                        }).ToList();
                    break;

                default:
                    return BadRequest(new
                    {
                        message = "Invalid groupBy value. " +
                                  "Use: daily, customer, bdo, or bdm"
                    });
            }

            
            var totalAmount = purchases.Sum(p => p.AmountPaid);
            var totalGold = purchases.Sum(p => p.GoldGrams);
            var totalTransactions = purchases.Count;

            return Ok(new DateRangeReportDTO
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalAmount = totalAmount,
                TotalGold = totalGold,
                TotalTransactions = totalTransactions,
                Breakdown = breakdown
            });
        }


    }
}