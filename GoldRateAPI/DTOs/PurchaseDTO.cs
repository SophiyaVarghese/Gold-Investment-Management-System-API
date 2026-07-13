using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.DTOs
{
    public class MakePurchaseDTO
    {
        [Required]
        public decimal AmountPaid { get; set; }

        [Required]
        public string PaymentRef { get; set; } = string.Empty;
    }

    public class PurchaseResponseDTO
    {
        public int PurchaseId { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal GoldGrams { get; set; }
        public decimal RatePerGram { get; set; }
        public decimal RatePerPavan { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsSchemeActive { get; set; } = false;
        public decimal BdoCommission { get; set; }
        public decimal BdmCommission { get; set; }
    }
}