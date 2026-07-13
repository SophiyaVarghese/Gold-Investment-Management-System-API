namespace GoldRateAPI.Models
{
    public class PerformanceBonus
    {
        public int Id { get; set; }
        public string BdmUserId { get; set; } = string.Empty;
        public int Month { get; set; }        
        public int Year { get; set; }         
        public decimal TotalTeamBusiness { get; set; }
        public decimal BonusPercentage { get; set; } = 5;
        public decimal BonusAmount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}