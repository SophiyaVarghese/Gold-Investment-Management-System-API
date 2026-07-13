
namespace GoldRateAPI.Models
{
    public class Commission
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public string EarnerUserId { get; set; } = string.Empty;
        public string EarnerRole { get; set; } = string.Empty;
        public decimal Percentage { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}