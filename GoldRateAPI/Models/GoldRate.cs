namespace GoldRateAPI.Models
{
    public class GoldRate
    {
        public int Id { get; set; }
        public DateTime RateDate { get; set; }
        public decimal RatePerGram { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}