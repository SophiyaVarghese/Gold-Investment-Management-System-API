using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.DTOs
{
    
    public class VerifyUserDTO
    {
        [Required]
        public string EmployeeOrCustomerId { get; set; }
            = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;
    }

    
    public class SendOtpDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }

    
    public class VerifyOtpDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string OtpCode { get; set; } = string.Empty;
    }

    
    public class ResetPasswordDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string OtpCode { get; set; } = string.Empty;

        [Required]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    
    public class OtpResponseDTO
    {
        public string Message { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
    }
}