using GoldRateAPI.Data;
using GoldRateAPI.DTOs;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoldRateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GoldRateController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("set-today-rate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetTodayRate(
            [FromBody] SetGoldRateDTO setGoldRateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var today = DateTime.UtcNow.Date;
            var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var existingRate = await _context.GoldRates
                .FirstOrDefaultAsync(g => g.RateDate == today);

            if (existingRate != null)
            {
                
                existingRate.RatePerGram = setGoldRateDto.RatePerGram;
                existingRate.CreatedBy = adminId ?? string.Empty;
                existingRate.CreatedAt = DateTime.UtcNow;
            }
            else
            {
                
                var newRate = new GoldRate
                {
                    RateDate = today,
                    RatePerGram = setGoldRateDto.RatePerGram,
                    CreatedBy = adminId ?? string.Empty,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.GoldRates.AddAsync(newRate);
            }

            await _context.SaveChangesAsync();

            return Ok(new GoldRateResponseDTO
            {
                RateDate = today,
                RatePerGram = setGoldRateDto.RatePerGram,
                RatePerPavan = setGoldRateDto.RatePerGram * 8,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = adminId ?? string.Empty
            });
        }

        [HttpGet("get-today-rate")]
        public async Task<IActionResult> GetTodayRate()
        {
            var today = DateTime.UtcNow.Date;

            var todayGoldRate = await _context.GoldRates
                .FirstOrDefaultAsync(g => g.RateDate == today);

            if (todayGoldRate == null)
                return NotFound(new { message = "Rate not set for today yet" });

            
            return Ok(new GoldRateResponseDTO
            {
                RateDate = todayGoldRate.RateDate,
                RatePerGram = todayGoldRate.RatePerGram,
                RatePerPavan = todayGoldRate.RatePerGram * 8,
                CreatedAt = todayGoldRate.CreatedAt,
                CreatedBy = todayGoldRate.CreatedBy
            });
        }
    }
}