namespace GoldRateAPI.DTOs
{
    // ─────────────────────────────────────
    // Shared — Pagination wrapper
    // ─────────────────────────────────────
    public class PagedResultDTO<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    // ─────────────────────────────────────
    // Shared — Gold rate header info
    // ─────────────────────────────────────
    public class GoldRateHeaderDTO
    {
        public decimal RatePerGram { get; set; }
        public decimal RatePerPavan { get; set; }
        public DateTime RateDate { get; set; }
    }

    // ─────────────────────────────────────
    // Shared — Own purchase row
    // ─────────────────────────────────────
    public class OwnPurchaseRowDTO
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal GoldGrams { get; set; }
        public DateTime MaturityDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    // ─────────────────────────────────────
    // Shared — Purchase ledger row (with gain/loss)
    // ─────────────────────────────────────
    public class PurchaseLedgerItemDTO
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal GoldGrams { get; set; }
        public decimal RateAtPurchase { get; set; }
        public decimal CurrentRate { get; set; }
        public decimal CurrentValue { get; set; }
        public decimal GainOrLoss { get; set; }
        public DateTime MaturityDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    // ─────────────────────────────────────
    // Shared — Team member row
    // ─────────────────────────────────────
    public class TeamMemberDTO
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string EmployeeOrCustomerId { get; set; } = string.Empty;
        public decimal TotalGoldPurchased { get; set; }
        public decimal TotalAmountPaid { get; set; }
    }

    // ─────────────────────────────────────
    // Shared — Date range report
    // ─────────────────────────────────────
    public class DateRangeReportDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalGold { get; set; }
        public int TotalTransactions { get; set; }
        public List<ReportBreakdownItemDTO> Breakdown { get; set; } = new();
    }

    public class ReportBreakdownItemDTO
    {

        public string Label { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal TotalGold { get; set; }
        public int TotalTransactions { get; set; }
    }

    // ─────────────────────────────────────
    // Admin Dashboard
    // ─────────────────────────────────────
    public class AdminDashboardDTO
    {
        
        public decimal TotalAmountTurnover { get; set; }
        public decimal TotalGoldTurnover { get; set; }
        public decimal TotalCommissionsGiven { get; set; }

        
        public int ActiveBdmCount { get; set; }
        public int InactiveBdmCount { get; set; }
        public int ActiveBdoCount { get; set; }
        public int InactiveBdoCount { get; set; }
        public int ActiveCustomerCount { get; set; }
        public int InactiveCustomerCount { get; set; }

       
        public GoldRateHeaderDTO? TodayGoldRate { get; set; }

       
        public List<PerformanceBonusDTO> PerformanceBonusesThisMonth
        { get; set; } = new();
    }

    public class PerformanceBonusDTO
    {
        public string BdmName { get; set; } = string.Empty;
        public string BdmEmployeeId { get; set; } = string.Empty;
        public decimal TotalTeamBusiness { get; set; }
        public decimal BonusAmount { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
    }

    // ─────────────────────────────────────
    // Customer Dashboard
    // ─────────────────────────────────────
    public class CustomerDashboardDTO
    {
        
        public string FullName { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string BdoName { get; set; } = string.Empty;
        public GoldRateHeaderDTO? TodayGoldRate { get; set; }

        
        public decimal TotalAmountPaid { get; set; }
        public decimal TotalGoldGrams { get; set; }
        public decimal CurrentTotalValue { get; set; }
        public decimal TotalGainOrLoss { get; set; }

        
        public PagedResultDTO<OwnPurchaseRowDTO> OwnTransactions
        { get; set; } = new();

        
        public PagedResultDTO<PurchaseLedgerItemDTO> PurchaseLedger
        { get; set; } = new();

        public string DashboardStatus { get; set; } = string.Empty;
       

        public string DashboardMessage { get; set; } = string.Empty;
       

        public bool IsInvestmentWindowOpen { get; set; }
        
    }

    // ─────────────────────────────────────
    // BDO Dashboard
    // ─────────────────────────────────────
    public class BdoDashboardDTO
    {
        // Header info
        public string FullName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string BdmName { get; set; } = string.Empty;
        public GoldRateHeaderDTO? TodayGoldRate { get; set; }

        public decimal TotalCommissionEarned { get; set; }
        public decimal CurrentWalletBalance { get; set; }
        public decimal OwnGoldPurchased { get; set; }
        public decimal TotalCustomerGoldPurchased { get; set; }

        public PagedResultDTO<OwnPurchaseRowDTO> OwnTransactions
        { get; set; } = new();

        public PagedResultDTO<TeamMemberDTO> Customers
        { get; set; } = new();

        public string DashboardStatus { get; set; } = string.Empty;

        public string DashboardMessage { get; set; } = string.Empty;

        public bool IsInvestmentWindowOpen { get; set; }
    }

    // ─────────────────────────────────────
    // BDM Dashboard
    // ─────────────────────────────────────
    public class BdmDashboardDTO
    {
        public string FullName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public GoldRateHeaderDTO? TodayGoldRate { get; set; }

        public decimal TotalCommissionEarned { get; set; }
        public decimal CurrentWalletBalance { get; set; }
        public decimal PerformanceBonusThisMonth { get; set; }
        public decimal OwnGoldPurchased { get; set; }
        public decimal TotalTeamGoldPurchased { get; set; }

        public PagedResultDTO<OwnPurchaseRowDTO> OwnTransactions
        { get; set; } = new();

        public PagedResultDTO<TeamMemberDTO> Bdos { get; set; } = new();

        public string DashboardStatus { get; set; } = string.Empty;

        public string DashboardMessage { get; set; } = string.Empty;

        public bool IsInvestmentWindowOpen { get; set; }
    }
}