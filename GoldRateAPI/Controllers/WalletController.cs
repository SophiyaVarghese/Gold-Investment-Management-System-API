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
    public class WalletController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;

        public WalletController(UserManager<ApplicationUser> userManager,AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ─────────────────────────────────────
        // GET wallet balance
        // ─────────────────────────────────────
        [HttpGet("balance")]
        [Authorize]
        public async Task<IActionResult> GetBalance()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin"
                });

            return Ok(new WalletBalanceDTO
            {
                WalletBalance = user.WalletBalance,
                IsSchemeActive = user.IsSchemeActive
            });
        }

        // ─────────────────────────────────────
        // GET all wallet transactions (ledger)
        // ─────────────────────────────────────
        [HttpGet("transactions")]
        [Authorize]
        public async Task<IActionResult> GetAllTransactions()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin"
                });

            var transactions = await _context.WalletTransactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            var response = transactions.Select(t => new WalletTransactionResponseDTO
                {
                    Id = t.Id,
                    Type = t.Type,
                    Amount = t.Amount,
                    BalanceAfter = t.BalanceAfter,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt
                }).ToList();

            return Ok(response);
        }

        // ─────────────────────────────────────
        // POST debit (withdrawal request)
        // ─────────────────────────────────────
        [HttpPost("debit")]
        [Authorize]
        public async Task<IActionResult> Debit([FromBody] DebitRequestDTO debitRqstDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found" });

            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "Account deactivated. Contact admin"
                });

            if (!user.IsSchemeActive)
                return BadRequest(new
                {
                    message = "No active scheme. Make your first purchase!"
                });

            if (debitRqstDto.Amount <= 0)
                return BadRequest(new
                {
                    message = "Withdrawal amount must be greater than 0"
                });

            if (debitRqstDto.Amount > user.WalletBalance)
                return BadRequest(new
                {
                    message = $"Insufficient balance. " +
                              $"Available: ₹{user.WalletBalance:N2}"
                });

            user.WalletBalance -= debitRqstDto.Amount;
            await _userManager.UpdateAsync(user);

            var debitTransaction = new WalletTransaction
            {
                UserId = userId ?? string.Empty,
                Type = "Debit",
                Amount = debitRqstDto.Amount,
                BalanceAfter = user.WalletBalance, 
                Description = debitRqstDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _context.WalletTransactions.AddAsync(debitTransaction);
            await _context.SaveChangesAsync();

            return Ok(new WalletTransactionResponseDTO
            {
                Id = debitTransaction.Id,
                Type = debitTransaction.Type,
                Amount = debitTransaction.Amount,
                BalanceAfter = debitTransaction.BalanceAfter,
                Description = debitTransaction.Description,
                CreatedAt = debitTransaction.CreatedAt
            });
        }
    }
}