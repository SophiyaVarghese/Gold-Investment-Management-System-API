using GoldRateAPI.Data;
using GoldRateAPI.DTOs;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public PurchaseController(UserManager<ApplicationUser> userManager,AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpPost("make-purchase")]
        [Authorize]
        public async Task<IActionResult> MakePurchase([FromBody] MakePurchaseDTO makePurchaseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found!" });

            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Please contact admin"
                });

            
            var istOffset = TimeSpan.FromHours(5.5);
            var nowIst = DateTime.UtcNow.Add(istOffset);

            if (nowIst.Hour < 8)
                return BadRequest(new
                {
                    message = "Investment window is currently closed. " +
                              "Investments are accepted between 8:00 AM and " +
                              "12:00 AM midnight IST. " +
                              $"Current IST time: {nowIst:hh:mm tt}. " +
                              "Please come back after 8:00 AM."
                });

           
            var hasMaturedInvestment = await _context.Purchases
                .AnyAsync(p => p.CustomerId == userId
                            && p.Status == "Active"
                            && p.MaturityDate.Date <= DateTime.UtcNow.Date);

            if (hasMaturedInvestment)
                return BadRequest(new
                {
                    message = "Your investment scheme has matured! " +
                              "Please claim your locked gold first before " +
                              "making a new investment. " +
                              "Visit your dashboard to claim your gold."
                });

           
            var existingPurchaseCount = await _context.Purchases.Where(p => p.CustomerId == userId).CountAsync();

            bool isFirstPurchase = existingPurchaseCount == 0;

            if (isFirstPurchase && makePurchaseDto.AmountPaid < 5000)
                return BadRequest(new
                {
                    message = "First purchase minimum amount is ₹5000"
                });

           
            var today = DateTime.UtcNow.Date;
            var todayGoldRate = await _context.GoldRates.FirstOrDefaultAsync(g => g.RateDate == today);

            if (todayGoldRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set yet. Contact admin."
                });

            
            var goldGrams = Math.Round(makePurchaseDto.AmountPaid / todayGoldRate.RatePerGram, 4);

            
            var userRoles = await _userManager.GetRolesAsync(user);
            var userRole = userRoles.FirstOrDefault();

           
            decimal bdoCommissionAmount = 0m;
            decimal bdmCommissionAmount = 0m;
            ApplicationUser? bdo = null;
            ApplicationUser? bdm = null;

           
            if (userRole == "Customer")
            {
                bdo = await _userManager.FindByIdAsync(user.CreatedByUserId);
                bdm = bdo != null
                    ? await _userManager.FindByIdAsync(bdo.CreatedByUserId)
                    : null;

                bdoCommissionAmount = makePurchaseDto.AmountPaid * 0.07m;
                bdmCommissionAmount = makePurchaseDto.AmountPaid * 0.02m;
            }
            else if (userRole == "BDO")
            {
                
                bdm = await _userManager.FindByIdAsync(user.CreatedByUserId);

                bdmCommissionAmount = makePurchaseDto.AmountPaid * 0.02m;
            }
            else if (userRole == "BDM")
            {
                // BDM purchases → no commission to anyone
                // BDM just locks their own gold
            }

            
            var paymentRef = string.IsNullOrEmpty(makePurchaseDto.PaymentRef)
                                || makePurchaseDto.PaymentRef == "string"
                                ? $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{userId![..8]}"
                                : makePurchaseDto.PaymentRef;

            
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                
                var newPurchase = new Purchase
                {
                    CustomerId = userId ?? string.Empty,
                    GoldRateId = todayGoldRate.Id,
                    AmountPaid = makePurchaseDto.AmountPaid,
                    GoldGrams = goldGrams,
                    PurchaseDate = DateTime.UtcNow,
                    MaturityDate = DateTime.UtcNow.AddDays(330),
                    Status = "Active",
                    PaymentRef = paymentRef
                };
                await _context.Purchases.AddAsync(newPurchase);

               
                await _context.SaveChangesAsync();

               
                if (bdo != null && bdoCommissionAmount > 0)
                {
                    var bdoCommission = new Commission
                    {
                        PurchaseId = newPurchase.Id,
                        EarnerUserId = bdo.Id,
                        EarnerRole = "BDO",
                        Percentage = 7,
                        Amount = bdoCommissionAmount,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _context.Commissions.AddAsync(bdoCommission);

                   
                    bdo.WalletBalance += bdoCommissionAmount;
                    await _userManager.UpdateAsync(bdo);

                    
                    await _context.WalletTransactions.AddAsync(new WalletTransaction
                        {
                            UserId = bdo.Id,
                            Type = "Credit",
                            Amount = bdoCommissionAmount,
                            BalanceAfter = bdo.WalletBalance,
                            Description =
                                $"7% commission from Purchase #{newPurchase.Id}",
                            CreatedAt = DateTime.UtcNow
                        });
                }

               
                if (bdm != null && bdmCommissionAmount > 0)
                {
                    var bdmCommission = new Commission
                    {
                        PurchaseId = newPurchase.Id,
                        EarnerUserId = bdm.Id,
                        EarnerRole = "BDM",
                        Percentage = 2,
                        Amount = bdmCommissionAmount,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _context.Commissions.AddAsync(bdmCommission);

                    
                    bdm.WalletBalance += bdmCommissionAmount;
                    await _userManager.UpdateAsync(bdm);

                    
                    await _context.WalletTransactions.AddAsync(new WalletTransaction
                        {
                            UserId = bdm.Id,
                            Type = "Credit",
                            Amount = bdmCommissionAmount,
                            BalanceAfter = bdm.WalletBalance,
                            Description =
                                $"2% commission from Purchase #{newPurchase.Id}",
                            CreatedAt = DateTime.UtcNow
                        });
                }

                
                if (bdm != null)
                {
                    await CheckAndCreditPerformanceBonus(bdm, newPurchase.Id);
                }
                
                else if (userRole == "BDM")
                {
                    await CheckAndCreditPerformanceBonus(user, newPurchase.Id);
                }

                
                if (isFirstPurchase)
                {
                    user.IsSchemeActive = true;
                    await _userManager.UpdateAsync(user);
                }

                
                await _context.SaveChangesAsync();

                
                await dbTransaction.CommitAsync();

                return Ok(new PurchaseResponseDTO
                {
                    PurchaseId = newPurchase.Id,
                    AmountPaid = newPurchase.AmountPaid,
                    GoldGrams = newPurchase.GoldGrams,
                    RatePerGram = todayGoldRate.RatePerGram,
                    RatePerPavan = todayGoldRate.RatePerGram * 8,
                    PurchaseDate = newPurchase.PurchaseDate,
                    MaturityDate = newPurchase.MaturityDate,
                    Status = newPurchase.Status,
                    IsSchemeActive = user.IsSchemeActive,
                    BdoCommission = bdoCommissionAmount,
                    BdmCommission = bdmCommissionAmount
                });
            }
            catch (Exception ex)
            {
                
                await dbTransaction.RollbackAsync();
                return BadRequest(new
                {
                    message = "Purchase failed",
                    error = ex.Message
                });
            }
        }

        // ─────────────────────────────────────
        // Performance Bonus Check (private helper)
        // ─────────────────────────────────────
        private async Task CheckAndCreditPerformanceBonus(ApplicationUser bdm, int triggeredByPurchaseId)
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);
            var monthEnd = monthStart.AddMonths(1);

            
            var alreadyGiven = await _context.PerformanceBonuses.AnyAsync(b =>
                    b.BdmUserId == bdm.Id &&
                    b.Month == now.Month &&
                    b.Year == now.Year);

            if (alreadyGiven) return;

           
            var bdoUsers = await _userManager .GetUsersInRoleAsync("BDO");
            var myBdos = bdoUsers
                .Where(b => b.CreatedByUserId == bdm.Id)
                .Select(b => b.Id)
                .ToList();

            
            var customerUsers = await _userManager.GetUsersInRoleAsync("Customer");
            var myCustomers = customerUsers
                .Where(c => myBdos.Contains(c.CreatedByUserId))
                .Select(c => c.Id)
                .ToList();

            
            var allTeamIds = new List<string> { bdm.Id };
            allTeamIds.AddRange(myBdos);
            allTeamIds.AddRange(myCustomers);

            
            var totalTeamBusiness = await _context.Purchases.Where(p =>
                    allTeamIds.Contains(p.CustomerId) &&
                    p.PurchaseDate >= monthStart &&
                    p.PurchaseDate < monthEnd)
                .SumAsync(p => p.AmountPaid);

           
            if (totalTeamBusiness >= 200000m)
            {
                var bonusAmount = totalTeamBusiness * 0.05m;

                
                var bonus = new PerformanceBonus
                {
                    BdmUserId = bdm.Id,
                    Month = now.Month,
                    Year = now.Year,
                    TotalTeamBusiness = totalTeamBusiness,
                    BonusPercentage = 5,
                    BonusAmount = bonusAmount,
                    CreatedAt = DateTime.UtcNow
                };
                await _context.PerformanceBonuses.AddAsync(bonus);

                
                bdm.WalletBalance += bonusAmount;
                await _userManager.UpdateAsync(bdm);

               
                await _context.WalletTransactions.AddAsync(new WalletTransaction
                    {
                        UserId = bdm.Id,
                        Type = "Credit",
                        Amount = bonusAmount,
                        BalanceAfter = bdm.WalletBalance,
                        Description =
                            $"Performance bonus - " +
                            $"{now:MMMM yyyy} " +
                            $"(Team business: ₹{totalTeamBusiness:N0})",
                        CreatedAt = DateTime.UtcNow
                    });
            }
        }

       
        [HttpPost("claim-gold")]
        [Authorize(Roles = "Customer,BDO,BDM")]
        public async Task<IActionResult> ClaimMaturedGold()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });

            
            var maturedPurchase = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.Status == "Active"
                         && p.MaturityDate.Date <= DateTime.UtcNow.Date)
                .FirstOrDefaultAsync();

            if (maturedPurchase == null)
                return BadRequest(new
                {
                    message = "No matured investment found to claim."
                });

            
            var totalGoldLocked = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.Status == "Active")
                .SumAsync(p => p.GoldGrams);

            var totalAmountPaid = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.Status == "Active")
                .SumAsync(p => p.AmountPaid);

            
            var activePurchases = await _context.Purchases
                .Where(p => p.CustomerId == userId
                         && p.Status == "Active")
                .ToListAsync();

            foreach (var purchase in activePurchases)
            {
                purchase.Status = "Redeemed";
                purchase.RedeemedAt = DateTime.UtcNow;
            }

            
            user.IsSchemeActive = false;
            await _userManager.UpdateAsync(user);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"🎉 Congratulations! You have successfully " +
                          $"purchased your locked gold of " +
                          $"{totalGoldLocked:F4} grams, accumulated " +
                          $"over 11 months. Total amount invested: " +
                          $"₹{totalAmountPaid:N2}. " +
                          $"You may reinvest to start a new gold " +
                          $"accumulation cycle.",
                totalGoldClaimed = totalGoldLocked,
                totalAmountInvested = totalAmountPaid,
                redeemedAt = DateTime.UtcNow
            });
        }

        
        [HttpPost("reinvest")]
        [Authorize(Roles = "Customer,BDO,BDM")]
        public async Task<IActionResult> Reinvest([FromBody] MakePurchaseDTO makePurchaseDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });

            
            if (user.IsSchemeActive)
                return BadRequest(new
                {
                    message = "You have an active investment. " +
                              "Please complete your current cycle before reinvesting."
                });

            
            var hasRedeemed = await _context.Purchases
                .AnyAsync(p => p.CustomerId == userId
                            && p.Status == "Redeemed");

            if (!hasRedeemed)
                return BadRequest(new
                {
                    message = "No completed investment cycle found. " +
                              "Please make your first investment instead."
                });

            
            var currentMaxCycle = await _context.Purchases
                .Where(p => p.CustomerId == userId)
                .MaxAsync(p => p.CycleNumber);

            int newCycleNumber = currentMaxCycle + 1;

           
            var istOffset = TimeSpan.FromHours(5.5);
            var nowIst = DateTime.UtcNow.Add(istOffset);
            if (nowIst.Hour < 8)
                return BadRequest(new
                {
                    message = "Investment window is closed. " +
                              "Please invest between 8:00 AM and " +
                              "12:00 AM midnight IST."
                });

            
            if (makePurchaseDto.AmountPaid < 5000)
                return BadRequest(new
                {
                    message = "To begin a new investment cycle, your first " +
                              "payment must be a minimum of ₹5,000 — " +
                              "same as your original first purchase. " +
                              "After this, you may invest any amount."
                });

            
            var today = DateTime.UtcNow.Date;
            var todayRate = await _context.GoldRates
                .FirstOrDefaultAsync(g => g.RateDate == today);

            if (todayRate == null)
                return BadRequest(new
                {
                    message = "Today's gold rate not set. Contact admin."
                });

            var goldGrams = Math.Round(
                makePurchaseDto.AmountPaid / todayRate.RatePerGram, 4);

            var paymentRef = string.IsNullOrEmpty(makePurchaseDto.PaymentRef)
                || makePurchaseDto.PaymentRef == "string"
                ? $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{userId![..8]}"
                : makePurchaseDto.PaymentRef;

            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var newPurchase = new Purchase
                {
                    CustomerId = userId ?? string.Empty,
                    GoldRateId = todayRate.Id,
                    AmountPaid = makePurchaseDto.AmountPaid,
                    GoldGrams = goldGrams,
                    PurchaseDate = DateTime.UtcNow,
                    MaturityDate = DateTime.UtcNow.AddDays(330),
                    Status = "Active",
                    CycleNumber = newCycleNumber,
                    PaymentRef = paymentRef
                };

                await _context.Purchases.AddAsync(newPurchase);
                await _context.SaveChangesAsync();

               
                user.IsSchemeActive = true;
                await _userManager.UpdateAsync(user);

                
                var userRoles = await _userManager.GetRolesAsync(user);
                var userRole = userRoles.FirstOrDefault();

                decimal bdoCommissionAmount = 0m;
                decimal bdmCommissionAmount = 0m;
                ApplicationUser? bdo = null;
                ApplicationUser? bdm = null;

                if (userRole == "Customer")
                {
                    bdo = await _userManager.FindByIdAsync(user.CreatedByUserId);
                    bdm = bdo != null
                        ? await _userManager.FindByIdAsync(bdo.CreatedByUserId)
                        : null;
                    bdoCommissionAmount = makePurchaseDto.AmountPaid * 0.07m;
                    bdmCommissionAmount = makePurchaseDto.AmountPaid * 0.02m;
                }
                else if (userRole == "BDO")
                {
                    bdm = await _userManager.FindByIdAsync(user.CreatedByUserId);
                    bdmCommissionAmount = makePurchaseDto.AmountPaid * 0.02m;
                }

                if (bdo != null && bdoCommissionAmount > 0)
                {
                    await _context.Commissions.AddAsync(new Commission
                    {
                        PurchaseId = newPurchase.Id,
                        EarnerUserId = bdo.Id,
                        EarnerRole = "BDO",
                        Percentage = 7,
                        Amount = bdoCommissionAmount,
                        CreatedAt = DateTime.UtcNow
                    });
                    bdo.WalletBalance += bdoCommissionAmount;
                    await _userManager.UpdateAsync(bdo);
                    await _context.WalletTransactions.AddAsync(new WalletTransaction
                    {
                        UserId = bdo.Id,
                        Type = "Credit",
                        Amount = bdoCommissionAmount,
                        BalanceAfter = bdo.WalletBalance,
                        Description = $"7% commission from Reinvestment " +
                                      $"#{newPurchase.Id} (Cycle {newCycleNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                if (bdm != null && bdmCommissionAmount > 0)
                {
                    await _context.Commissions.AddAsync(new Commission
                    {
                        PurchaseId = newPurchase.Id,
                        EarnerUserId = bdm.Id,
                        EarnerRole = "BDM",
                        Percentage = 2,
                        Amount = bdmCommissionAmount,
                        CreatedAt = DateTime.UtcNow
                    });
                    bdm.WalletBalance += bdmCommissionAmount;
                    await _userManager.UpdateAsync(bdm);
                    await _context.WalletTransactions.AddAsync(new WalletTransaction
                    {
                        UserId = bdm.Id,
                        Type = "Credit",
                        Amount = bdmCommissionAmount,
                        BalanceAfter = bdm.WalletBalance,
                        Description = $"2% commission from Reinvestment " +
                                      $"#{newPurchase.Id} (Cycle {newCycleNumber})",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                if (bdm != null)
                    await CheckAndCreditPerformanceBonus(bdm, newPurchase.Id);

                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return Ok(new
                {
                    message = $"🌟 Welcome to your new investment cycle! " +
                              $"Your reinvestment of ₹{makePurchaseDto.AmountPaid:N2} " +
                              $"has locked {goldGrams:F4} grams of gold at " +
                              $"₹{todayRate.RatePerGram:N2}/gram. " +
                              $"Your gold will mature in 330 days on " +
                              $"{DateTime.UtcNow.AddDays(330):dd-MMM-yyyy}.",
                    cycleNumber = newCycleNumber,
                    goldGrams = goldGrams,
                    maturityDate = DateTime.UtcNow.AddDays(330),
                    paymentRef = paymentRef
                });
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                return BadRequest(new
                {
                    message = "Reinvestment failed. Please try again.",
                    error = ex.Message
                });
            }
        }
    }
}