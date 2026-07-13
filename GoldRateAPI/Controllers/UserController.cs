using GoldRateAPI.DTOs;
using GoldRateAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GoldRateAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // ─────────────────────────────────────
        // Admin creates BDM
        // ─────────────────────────────────────
        [HttpPost("create-bdm")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateBDM(
            [FromBody] CreateStaffDTO createStaffDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingEmail = await _userManager
                .FindByEmailAsync(createStaffDto.Email);
            if (existingEmail != null)
                return BadRequest(new
                {
                    message = "Email already exists"
                });

            var existingUsername = await _userManager
                .FindByNameAsync(createStaffDto.UserName);
            if (existingUsername != null)
                return BadRequest(new
                {
                    message = "Username already exists"
                });

            var adminId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var newBDM = new ApplicationUser
            {
                FullName = createStaffDto.FullName,
                UserName = createStaffDto.UserName,
                Email = createStaffDto.Email,
                Phone = createStaffDto.Phone,
                Address = createStaffDto.Address,
                DOB = createStaffDto.DOB,
                AadharNumber = createStaffDto.AadharNumber,
                PANNumber = createStaffDto.PANNumber,
                AccountNumber = createStaffDto.AccountNumber,
                BankName = createStaffDto.BankName,
                BankBranch = createStaffDto.BankBranch,
                IFSCCode = createStaffDto.IFSCCode,
                EmployeeId = await GenerateEmployeeId("BDM"),
                EmailConfirmed = true,
                CreatedByUserId = adminId ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager
                .CreateAsync(newBDM, createStaffDto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(newBDM, "BDM");

            return Ok(new UserResponseDTO
            {
                Id = newBDM.Id,
                FullName = newBDM.FullName,
                Email = newBDM.Email ?? string.Empty,
                Phone = newBDM.Phone,
                Address = newBDM.Address,
                EmployeeId = newBDM.EmployeeId,
                Role = "BDM",
                IsActive = newBDM.IsActive,
                CreatedAt = newBDM.CreatedAt,
                CreatedByUserId = newBDM.CreatedByUserId
            });
        }

        // ─────────────────────────────────────
        // BDM creates BDO
        // ─────────────────────────────────────
        [HttpPost("create-bdo")]
        [Authorize(Roles = "BDM")]
        public async Task<IActionResult> CreateBDO(
            [FromBody] CreateStaffDTO createStaffDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingEmail = await _userManager
                .FindByEmailAsync(createStaffDto.Email);
            if (existingEmail != null)
                return BadRequest(new
                {
                    message = "Email already exists"
                });

            var existingUsername = await _userManager
                .FindByNameAsync(createStaffDto.UserName);
            if (existingUsername != null)
                return BadRequest(new
                {
                    message = "Username already exists"
                });

            var bdmId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var newBDO = new ApplicationUser
            {
                FullName = createStaffDto.FullName,
                UserName = createStaffDto.UserName,
                Email = createStaffDto.Email,
                Phone = createStaffDto.Phone,
                Address = createStaffDto.Address,
                DOB = createStaffDto.DOB,
                AadharNumber = createStaffDto.AadharNumber,
                PANNumber = createStaffDto.PANNumber,
                AccountNumber = createStaffDto.AccountNumber,
                BankName = createStaffDto.BankName,
                BankBranch = createStaffDto.BankBranch,
                IFSCCode = createStaffDto.IFSCCode,
                EmployeeId = await GenerateEmployeeId("BDO"),
                EmailConfirmed = true,
                CreatedByUserId = bdmId ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager
                .CreateAsync(newBDO, createStaffDto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(newBDO, "BDO");

            return Ok(new UserResponseDTO
            {
                Id = newBDO.Id,
                FullName = newBDO.FullName,
                Email = newBDO.Email ?? string.Empty,
                Phone = newBDO.Phone,
                Address = newBDO.Address,
                EmployeeId = newBDO.EmployeeId,
                Role = "BDO",
                IsActive = newBDO.IsActive,
                CreatedAt = newBDO.CreatedAt,
                CreatedByUserId = newBDO.CreatedByUserId
            });
        }

        // ─────────────────────────────────────
        // BDO creates Customer
        // ─────────────────────────────────────
        [HttpPost("create-customer")]
        [Authorize(Roles = "BDO")]
        public async Task<IActionResult> CreateCustomer(
            [FromBody] CreateCustomerDTO createCustomerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingEmail = await _userManager
                .FindByEmailAsync(createCustomerDto.Email);
            if (existingEmail != null)
                return BadRequest(new
                {
                    message = "Email already exists"
                });

            var existingUsername = await _userManager
                .FindByNameAsync(createCustomerDto.UserName);
            if (existingUsername != null)
                return BadRequest(new
                {
                    message = "Username already exists"
                });

            var bdoId = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var newCustomer = new ApplicationUser
            {
                FullName = createCustomerDto.FullName,
                UserName = createCustomerDto.UserName,
                Email = createCustomerDto.Email,
                Phone = createCustomerDto.Phone,
                Address = createCustomerDto.Address,
                DOB = createCustomerDto.DOB,
                AadharNumber = createCustomerDto.AadharNumber,
                PANNumber = createCustomerDto.PANNumber,
                AccountNumber = createCustomerDto.AccountNumber,
                BankName = createCustomerDto.BankName,
                BankBranch = createCustomerDto.BankBranch,
                IFSCCode = createCustomerDto.IFSCCode,
                CustomerId = await GenerateEmployeeId("Customer"),
                EmployeeId = string.Empty,
                EmailConfirmed = true,
                CreatedByUserId = bdoId ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await _userManager
                .CreateAsync(newCustomer, createCustomerDto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager
                .AddToRoleAsync(newCustomer, "Customer");

            return Ok(new UserResponseDTO
            {
                Id = newCustomer.Id,
                FullName = newCustomer.FullName,
                Email = newCustomer.Email ?? string.Empty,
                Phone = newCustomer.Phone,
                Address = newCustomer.Address,
                CustomerId = newCustomer.CustomerId,
                Role = "Customer",
                IsActive = newCustomer.IsActive,
                CreatedAt = newCustomer.CreatedAt,
                CreatedByUserId = newCustomer.CreatedByUserId
            });
        }

        // ─────────────────────────────────────
        // Helper — Generate Employee/Customer ID
        // ─────────────────────────────────────
        private async Task<string> GenerateEmployeeId(string role)
        {
            string prefix = role switch
            {
                "Admin" => "ADM",
                "BDM" => "BDM",
                "BDO" => "BDO",
                "Customer" => "CUS",
                _ => "EMP"
            };

            var usersInRole = await _userManager
                .GetUsersInRoleAsync(role);

            int maxNumber = 0;
            foreach (var user in usersInRole)
            {
                var idToCheck = role == "Customer"
                    ? user.CustomerId
                    : user.EmployeeId;

                var parts = idToCheck.Split('-');
                if (parts.Length == 2 &&
                    int.TryParse(parts[1], out int number))
                {
                    if (number > maxNumber)
                        maxNumber = number;
                }
            }

            int newNumber = maxNumber + 1;
            return $"{prefix}-{newNumber:D6}";
        }

        // ─────────────────────────────────────
        // Get BDM Lists
        // ─────────────────────────────────────
        [HttpGet("bdm-list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetBdmList()
        {
            var bdmList = await _userManager.GetUsersInRoleAsync("BDM");

            var response = bdmList.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Phone = u.Phone,
                EmployeeId = u.EmployeeId,
                Role = "BDM",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                CreatedByUserId = u.CreatedByUserId
            }).ToList();

            return Ok(response);
        }

        // ─────────────────────────────────────
        // Get BDO Lists
        // ─────────────────────────────────────

        [HttpGet("bdo-list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetBdoList()
        {
            var bdoList = await _userManager.GetUsersInRoleAsync("BDO");

            var response = bdoList.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Phone = u.Phone,
                EmployeeId = u.EmployeeId,
                Role = "BDO",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                CreatedByUserId = u.CreatedByUserId
            }).ToList();

            return Ok(response);
        }

        // ─────────────────────────────────────
        // Get Customers Lists
        // ─────────────────────────────────────

        [HttpGet("customers-list")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetCustomersList()
        {
            var customersList = await _userManager.GetUsersInRoleAsync("Customer");

            var response = customersList.Select(u => new UserResponseDTO
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Phone = u.Phone,
                CustomerId = u.CustomerId,            
                Role = "Customer",
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                CreatedByUserId = u.CreatedByUserId
            }).ToList();

            return Ok(response);
        }

        // ─────────────────────────────────────
        // Toggle Activate - Activate/Deactivate Users
        // ─────────────────────────────────────

        [HttpPut("toggle-active/{userId}")]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> ToggleActive(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });
            user.IsActive = !user.IsActive;      
            await _userManager.UpdateAsync(user);
            return Ok(new { user.IsActive,  user.FullName });
            
        }
    }
}