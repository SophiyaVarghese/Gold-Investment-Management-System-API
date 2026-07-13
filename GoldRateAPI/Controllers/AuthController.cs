using GoldRateAPI.DTOs;
using GoldRateAPI.Interfaces;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO loginDto)
        {
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            ApplicationUser? user;

            if (loginDto.UsernameOrEmail.Contains("@"))
                user = await _userManager
                    .FindByEmailAsync(loginDto.UsernameOrEmail);
            else
                user = await _userManager
                    .FindByNameAsync(loginDto.UsernameOrEmail);

            
            if (user == null)
                return Unauthorized(new
                {
                    message = "Invalid Credentials"
                });

           
            if (!user.IsActive)
                return Unauthorized(new
                {
                    message = "Account Deactivated. Contact Admin"
                });

            
            var isLocked = await _userManager.IsLockedOutAsync(user);
            if (isLocked)
            {
                var remainingTime = user.LockoutEnd!.Value
                    - DateTimeOffset.UtcNow;

                var remainingMinutes = Math.Ceiling(
                    remainingTime.TotalMinutes);

                return Unauthorized(new
                {
                    message = $"Account locked due to multiple failed attempts. Try again after {remainingMinutes} minute(s)."
                });
            }

            
            var passwordValid = await _userManager
                .CheckPasswordAsync(user, loginDto.Password);

            if (!passwordValid)
            {
                
                await _userManager.AccessFailedAsync(user);

                var failedCount = await _userManager
                    .GetAccessFailedCountAsync(user);

                
                var isNowLocked = await _userManager
                    .IsLockedOutAsync(user);

                if (isNowLocked)
                {
                    
                    var emailBody = $@"
                        <h2>Security Alert</h2>
                        <p>Hello {user.FullName},</p>
                        <p>Someone tried to login to your account 
                           <strong>5 times</strong> and failed.</p>
                        <p>Your account has been locked for 
                           <strong>30 minutes</strong> for security 
                           reasons.</p>
                        <p>If this wasn't you, please contact support 
                           immediately and consider changing your 
                           password after the lockout period.</p>
                        <p>Time of lockout: 
                           {DateTime.UtcNow:dd-MM-yyyy HH:mm} UTC</p>
                        <br>
                        <p>Gold Rate Lock-In Security Team</p>
                    ";

                    if (!string.IsNullOrEmpty(user.Email))
                    {
                        await _emailService.SendEmailAsync(
                            user.Email,
                            "Security Alert: Account Locked",
                            emailBody);
                    }

                    return Unauthorized(new
                    {
                        message = "Account locked for 30 minutes due to 5 failed login attempts. Check your email for details."
                    });
                }
                else
                {
                    var remainingAttempts = 5 - failedCount;
                    return Unauthorized(new
                    {
                        message = $"Invalid Credentials. {remainingAttempts} attempt(s) remaining before account lockout."
                    });
                }
            }

            
            await _userManager.ResetAccessFailedCountAsync(user);

            
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Customer";

            return Ok(new LoginResponseDTO
            {
                FullName = user.FullName,
                Role = role,
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Token = GenerateJwtToken(user, role)
            });
        }

      

        private string GenerateJwtToken(
            ApplicationUser user, string role)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey!));
            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email,
                    user.Email ?? ""),
                new Claim(ClaimTypes.Name, user.UserName ?? ""),
                new Claim(ClaimTypes.Role, role),
                new Claim("FullName", user.FullName),
                new Claim(JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDTO changePwdDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (changePwdDto.NewPassword != changePwdDto.ConfirmPassword)
                return BadRequest(new
                {
                    message = "New password and confirm password should match"
                });

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var loginUser = await _userManager.FindByIdAsync(userId ?? string.Empty);

            if (loginUser == null)
                return BadRequest(new { message = "User not found" });

            var verifyOldPwd = await _userManager.CheckPasswordAsync(loginUser, changePwdDto.OldPassword);

            if (!verifyOldPwd)
                return BadRequest(new
                {
                    message = "Current password is incorrect"
                });

            var changePwd = await _userManager.ChangePasswordAsync(loginUser,changePwdDto.OldPassword,changePwdDto.NewPassword);

            if (!changePwd.Succeeded)
                return BadRequest(changePwd.Errors);

            return Ok(new { message = "Password changed successfully" });
        }
    }
}
