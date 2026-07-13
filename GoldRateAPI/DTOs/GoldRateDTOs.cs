using System.ComponentModel.DataAnnotations;

namespace GoldRateAPI.DTOs
{
    public class SetGoldRateDTO
    {
        [Required]
        public decimal RatePerGram { get; set; }
    }
    public class GoldRateResponseDTO
    {
        public DateTime RateDate { get; set; }
        public decimal RatePerGram { get; set; }
        public decimal RatePerPavan { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
