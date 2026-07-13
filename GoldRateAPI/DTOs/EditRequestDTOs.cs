using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.DTOs
{
    public class SubmitEditRequestDTO
    {
        [Required]
        public string FieldName { get; set; } = string.Empty;
        public string? NewValue { get; set; }
        public string? NewBankName { get; set; }
        public string? NewBankBranch { get; set; }
        public string? NewAccountNumber { get; set; }
        public string? NewIFSCCode { get; set; }
    }

    public class EditRequestResponseDTO
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FullName{ get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public string OldValue { get; set; } = string.Empty;
        public string NewValue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; } 
    }

}
