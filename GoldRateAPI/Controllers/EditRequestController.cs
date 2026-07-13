using GoldRateAPI.Data;
using GoldRateAPI.DTOs;
using GoldRateAPI.Interfaces;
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
    public class EditRequestController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public EditRequestController(
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            IEmailService emailService)
        {
            _userManager = userManager;
            _context = context;
            _emailService = emailService;
        }

        // ─────────────────────────────────────
        // Step 1 — User submits change request
        // ─────────────────────────────────────
        [HttpPost("submit")]
        [Authorize]
        public async Task<IActionResult> Submit(
            [FromBody] SubmitEditRequestDTO editRqstDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            string[] allowedFields = {
                "Phone", "Address", "BankDetails",
                "AadharNumber", "PANNumber"
            };

            if (!allowedFields.Contains(editRqstDto.FieldName))
                return BadRequest(new
                {
                    message = "This field cannot be edited via request"
                });

            
            if (editRqstDto.FieldName == "BankDetails")
            {
                if (string.IsNullOrEmpty(editRqstDto.NewBankName) ||
                    string.IsNullOrEmpty(editRqstDto.NewBankBranch) ||
                    string.IsNullOrEmpty(editRqstDto.NewAccountNumber) ||
                    string.IsNullOrEmpty(editRqstDto.NewIFSCCode))
                {
                    return BadRequest(new
                    {
                        message = "All bank fields are required " +
                                  "(BankName, BankBranch, AccountNumber, IFSCCode)"
                    });
                }
            }
            else
            {
                if (string.IsNullOrEmpty(editRqstDto.NewValue))
                    return BadRequest(new { message = "NewValue is required" });
            }

            
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager
                .FindByIdAsync(userId ?? string.Empty);

            if (user == null)
                return BadRequest(new { message = "User not found!" });

           
            var oldValue = editRqstDto.FieldName switch
            {
                "Phone" => user.Phone ?? string.Empty,
                "Address" => user.Address ?? string.Empty,
                "AadharNumber" => user.AadharNumber ?? string.Empty,
                "PANNumber" => user.PANNumber ?? string.Empty,
                "BankDetails" =>
                    $"BankName:{user.BankName}|" +
                    $"BankBranch:{user.BankBranch}|" +
                    $"AccountNumber:{user.AccountNumber}|" +
                    $"IFSCCode:{user.IFSCCode}",
                _ => string.Empty
            };

            
            var newValue = editRqstDto.FieldName == "BankDetails"
                ? $"BankName:{editRqstDto.NewBankName}|" +
                  $"BankBranch:{editRqstDto.NewBankBranch}|" +
                  $"AccountNumber:{editRqstDto.NewAccountNumber}|" +
                  $"IFSCCode:{editRqstDto.NewIFSCCode}"
                : editRqstDto.NewValue ?? string.Empty;

            
            var editRequest = new EditRequest
            {
                UserId = userId ?? string.Empty,
                FieldName = editRqstDto.FieldName,
                OldValue = oldValue,
                NewValue = newValue,
                Status = "Pending",
                RequestedAt = DateTime.UtcNow
            };

            await _context.EditRequests.AddAsync(editRequest);
            await _context.SaveChangesAsync();

            
            var adminUsers = await _userManager
                .GetUsersInRoleAsync("Admin");
            var admin = adminUsers.FirstOrDefault();

            if (admin != null && !string.IsNullOrEmpty(admin.Email))
            {
                var adminEmailBody = $@"
                    <h2>New Edit Request</h2>
                    <p>Hello Admin,</p>
                    <p><strong>{user.FullName}</strong> has submitted
                       a change request.</p>
                    <p>Field: <strong>{editRqstDto.FieldName}</strong></p>
                    <p>Current value: {oldValue}</p>
                    <p>Requested new value: {newValue}</p>
                    <p>Please login to the admin dashboard to
                       approve or reject this request.</p>
                    <br>
                    <p>Gold Rate Lock-In System</p>
                ";

                await _emailService.SendEmailAsync(
                    admin.Email,
                    $"New Edit Request from {user.FullName}",
                    adminEmailBody);
            }

            return Ok(new EditRequestResponseDTO
            {
                Id = editRequest.Id,
                UserId = userId ?? string.Empty,
                FullName = user.FullName,
                FieldName = editRequest.FieldName,
                OldValue = editRequest.OldValue,
                NewValue = editRequest.NewValue,
                Status = editRequest.Status,
                RequestedAt = editRequest.RequestedAt
            });
        }

        // ─────────────────────────────────────
        // Step 2 — Admin views pending requests
        // ─────────────────────────────────────
        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingList()
        {
            var pendingList = await _context.EditRequests
                .Where(r => r.Status == "Pending")
                .ToListAsync();

            var response = new List<EditRequestResponseDTO>();

            foreach (var request in pendingList)
            {
                var user = await _userManager
                    .FindByIdAsync(request.UserId);

                response.Add(new EditRequestResponseDTO
                {
                    Id = request.Id,
                    UserId = request.UserId,
                    FullName = user?.FullName ?? "Unknown",
                    FieldName = request.FieldName,
                    OldValue = request.OldValue,
                    NewValue = request.NewValue,
                    Status = request.Status,
                    RequestedAt = request.RequestedAt
                });
            }

            return Ok(response);
        }

        // ─────────────────────────────────────
        // Step 3 — Admin approves request
        // ─────────────────────────────────────
        [HttpPut("approve/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveRequest(int id)
        {
           
            var editRequest = await _context.EditRequests.FindAsync(id);
            if (editRequest == null)
                return NotFound(new { message = "Request not found" });

           
            var user = await _userManager
                .FindByIdAsync(editRequest.UserId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            
            switch (editRequest.FieldName)
            {
                case "Phone":
                    user.Phone = editRequest.NewValue;
                    break;

                case "Address":
                    user.Address = editRequest.NewValue;
                    break;

                case "AadharNumber":
                    user.AadharNumber = editRequest.NewValue;
                    break;

                case "PANNumber":
                    user.PANNumber = editRequest.NewValue;
                    break;

                case "BankDetails":
                    var parts = editRequest.NewValue.Split('|');
                    foreach (var part in parts)
                    {
                        var keyValue = part.Split(':');
                        if (keyValue.Length != 2) continue;

                        switch (keyValue[0].Trim())
                        {
                            case "BankName":
                                user.BankName = keyValue[1].Trim(); break;
                            case "BankBranch":
                                user.BankBranch = keyValue[1].Trim(); break;
                            case "AccountNumber":
                                user.AccountNumber = keyValue[1].Trim(); break;
                            case "IFSCCode":
                                user.IFSCCode = keyValue[1].Trim(); break;
                        }
                    }
                    break;
            }

            
            await _userManager.UpdateAsync(user);

            
            editRequest.Status = "Approved";
            await _context.SaveChangesAsync();

            
            if (!string.IsNullOrEmpty(user.Email))
            {
                var emailBody = $@"
                    <h2>Request Approved</h2>
                    <p>Hello {user.FullName},</p>
                    <p>Your changing request has been accepted.</p>
                    <p>Your <strong>{editRequest.FieldName}</strong>
                       has been updated successfully.</p>
                    <p>New value: <strong>{editRequest.NewValue}</strong></p>
                    <p>If you didn't request this change, please contact
                       support immediately.</p>
                    <br>
                    <p>Gold Rate Lock-In Security Team</p>
                ";

                await _emailService.SendEmailAsync(
                    user.Email,
                    "Your Details Updated Successfully",
                    emailBody);
            }

            return Ok(new
            {
                message = "Request approved and user updated successfully"
            });
        }

        // ─────────────────────────────────────
        // Step 4 — Admin rejects request
        // ─────────────────────────────────────
        [HttpPut("reject/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectRequest(int id)
        {
            
            var editRequest = await _context.EditRequests.FindAsync(id);
            if (editRequest == null)
                return NotFound(new { message = "Request not found" });

            
            var user = await _userManager
                .FindByIdAsync(editRequest.UserId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            
            editRequest.Status = "Rejected";
            await _context.SaveChangesAsync();

            
            if (!string.IsNullOrEmpty(user.Email))
            {
                var emailBody = $@"
                    <h2>Request Rejected</h2>
                    <p>Hello {user.FullName},</p>
                    <p>Your request to change
                       <strong>{editRequest.FieldName}</strong>
                       has been rejected.</p>
                    <p>If you have any queries please contact
                       the support team.</p>
                    <br>
                    <p>Gold Rate Lock-In Security Team</p>
                ";

                await _emailService.SendEmailAsync(
                    user.Email,
                    "Your Change Request Has Been Rejected",
                    emailBody);
            }

            return Ok(new { message = "Request rejected successfully" });
        }
    }
}