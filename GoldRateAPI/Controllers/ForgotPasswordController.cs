using GoldRateAPI.Data;
using GoldRateAPI.DTOs;
using GoldRateAPI.Interfaces;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _environment;

        public ForgotPasswordController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            IConfiguration configuration,
            IEmailService emailService,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
            _environment = environment;
        }

        // ─────────────────────────────────────
        // Step 1 — Verify user identity
        // ─────────────────────────────────────
        [HttpPost("verify-user")]
        public async Task<IActionResult> VerifyUser(
            [FromBody] VerifyUserDTO verifyUserDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    (u.EmployeeId == verifyUserDto.EmployeeOrCustomerId ||
                     u.CustomerId == verifyUserDto.EmployeeOrCustomerId) &&
                     u.Phone == verifyUserDto.Phone);

            if (user == null)
                return BadRequest(new
                {
                    message = "User not found!"
                });

            if (!user.IsActive)
                return BadRequest(new
                {
                    message = "User not active. Please contact admin."
                });

            return Ok(new
            {
                userId = user.Id,
                message = "User verified successfully"
            });
        }

        // ─────────────────────────────────────
        // Step 2 — Send OTP to registered email
        // ─────────────────────────────────────
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp(
            [FromBody] SendOtpDTO sendOtpDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager
                .FindByIdAsync(sendOtpDto.UserId);

            if (user == null)
                return BadRequest(new
                {
                    message = "User not found"
                });

            var random = new Random();
            var otpCode = random.Next(100000, 999999).ToString();

            var otpVerification = new OtpVerification
            {
                UserId = user.Id,
                OtpCode = otpCode,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5),
                IsUsed = false
            };

            await _context.OtpVerifications.AddAsync(otpVerification);
            await _context.SaveChangesAsync();

            
            var emailBody = $@"
                <h2>Password Reset OTP</h2>
                <p>Hello {user.FullName},</p>
                <p>Your OTP for password reset is:</p>
                <h1 style='letter-spacing: 5px; color: #2c3e50;'>{otpCode}</h1>
                <p>This OTP is valid for <strong>5 minutes</strong>.</p>
                <p>If you didn't request this, please ignore this email
                   or contact support.</p>
                <br>
                <p>Gold Rate Lock-In Security Team</p>
            ";

            if (!string.IsNullOrEmpty(user.Email))
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Your Password Reset OTP",
                    emailBody);
            }

           
            if (_environment.IsDevelopment())
            {
                return Ok(new
                {
                    message = "OTP sent successfully (Development mode)",
                    userId = user.Id,
                    otpCode = otpCode
                });
            }

            return Ok(new
            {
                message = "OTP sent to your registered email",
                userId = user.Id
            });
        }

        // ─────────────────────────────────────
        // Step 3 — Verify OTP
        // ─────────────────────────────────────
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(
            [FromBody] VerifyOtpDTO verifyOtpDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var otp = await _context.OtpVerifications
                .Where(o => o.UserId == verifyOtpDto.UserId
                         && o.OtpCode == verifyOtpDto.OtpCode
                         && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null)
                return BadRequest(new
                {
                    message = "OTP not found"
                });

            if (otp.ExpiresAt < DateTime.UtcNow)
                return BadRequest(new
                {
                    message = "OTP Expired"
                });

            return Ok(new
            {
                message = "OTP verified successfully"
            });
        }

        // ─────────────────────────────────────
        // Step 4 — Reset password
        // ─────────────────────────────────────
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDTO resetPasswordDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (resetPasswordDto.NewPassword != resetPasswordDto.ConfirmPassword)
                return BadRequest(new
                {
                    message = "New password and confirm password should match"
                });

            var otp = await _context.OtpVerifications
                .Where(o => o.UserId == resetPasswordDto.UserId
                         && o.OtpCode == resetPasswordDto.OtpCode
                         && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

            if (otp == null)
                return BadRequest(new
                {
                    message = "Invalid OTP"
                });

            if (otp.ExpiresAt < DateTime.UtcNow)
                return BadRequest(new
                {
                    message = "OTP expired"
                });

            var user = await _userManager
                .FindByIdAsync(resetPasswordDto.UserId);

            if (user == null)
                return BadRequest(new
                {
                    message = "User not found"
                });

            var token = await _userManager
                .GeneratePasswordResetTokenAsync(user);

            var result = await _userManager
                .ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(new { message = result.Errors });

            otp.IsUsed = true;
            await _context.SaveChangesAsync();

            
            await _userManager.ResetAccessFailedCountAsync(user);

           
            var confirmBody = $@"
                <h2>Password Changed Successfully</h2>
                <p>Hello {user.FullName},</p>
                <p>Your password was changed successfully on 
                   {DateTime.UtcNow:dd-MM-yyyy HH:mm} UTC.</p>
                <p>If you didn't make this change, contact support 
                   immediately.</p>
                <br>
                <p>Gold Rate Lock-In Security Team</p>
            ";

            if (!string.IsNullOrEmpty(user.Email))
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "Password Changed Successfully",
                    confirmBody);
            }

            return Ok(new { message = "Password reset successful" });
        }
    }
}