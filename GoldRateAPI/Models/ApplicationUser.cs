using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime? DOB { get; set; }

        [RegularExpression(@"^[0-9]{10}$")]
        public string Phone { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9]{12}$")]
        public string AadharNumber { get; set; } = string.Empty;

        [RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$")]
        public string PANNumber { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9]{9,18}$")]
        public string AccountNumber { get; set; } = string.Empty;

        public string BankName { get; set; } = string.Empty;
        public string BankBranch { get; set; } = string.Empty;

        [RegularExpression(@"^[A-Z]{4}0[A-Z0-9]{6}$")]
        public string IFSCCode { get; set; } = string.Empty;

        public string EmployeeId { get; set; } = string.Empty;

        public string CustomerId { get; set; } = string.Empty;

        public string CreatedByUserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true; 
        public bool IsSchemeActive { get; set; } = false; 
        public decimal WalletBalance { get; set; } = 0;
        
    }
}