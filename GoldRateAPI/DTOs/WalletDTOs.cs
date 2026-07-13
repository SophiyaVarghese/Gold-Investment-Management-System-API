using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.DTOs
{
    public class WalletBalanceDTO
    {
        public decimal WalletBalance { get; set;  }
        public bool IsSchemeActive {  get; set; }
    }

    public class WalletTransactionResponseDTO
    {
        public int Id { get; set; }
        public string Type { get; set; } =string.Empty; //"Credit" or "Debit"
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class DebitRequestDTO
    {
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
    }
}
