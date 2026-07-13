using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GoldRateAPI.DTOs
{
    
    public class CreateStaffDTO
    {
        [Required] public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string UserName { get; set; } = string.Empty;  
        [Required] public string Password { get; set; } = string.Empty;
        
        public string EmployeeId { get; set; } = string.Empty;
        [JsonPropertyName("dob")]
        public DateTime? DOB { get; set; }
        [JsonPropertyName("aadharNumber")]
        public string AadharNumber { get; set; } = string.Empty;
        [JsonPropertyName("panNumber")]
        public string PANNumber { get; set; } = string.Empty;
        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankBranch { get; set; } = string.Empty;
        [JsonPropertyName("ifscCode")]
        public string IFSCCode { get; set; } = string.Empty;
    }


    public class CreateCustomerDTO
    {
        [Required] public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string UserName { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        [JsonPropertyName("dob")]
        public DateTime? DOB { get; set; }
        [JsonPropertyName("aadharNumber")]
        public string AadharNumber { get; set; } = string.Empty;
        [JsonPropertyName("panNumber")]
        public string PANNumber { get; set; } = string.Empty;
        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankBranch { get; set; } = string.Empty;
        [JsonPropertyName("ifscCode")]
        public string IFSCCode { get; set; } = string.Empty;
    }

    
    public class LoginDTO
    {
        [Required]
        public string UsernameOrEmail { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class UserResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime? DOB { get; set; }
        public string AadharNumber { get; set; } = string.Empty;
        public string PANNumber { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string BankBranch { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedByUserId { get; set; } = string.Empty;
    }
    public class ChangePasswordDTO
    {
        [Required]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}