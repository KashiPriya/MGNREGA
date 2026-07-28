namespace MGNREGA.Models.EntityModel
{
    // ---------- STEP 2: Planning & Financials ----------
    public class PlanningAndFinancials
    {
        public string StatePlannedUnit { get; set; } = null!;
        public string BlockTarget { get; set; } = null!;
        public string GPTarget { get; set; } = null!;
        public string TotalPlanned { get; set; } = null!;
        public decimal? EstimatedCost { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public decimal? ReleasedAmount { get; set; }
        public decimal? FinanceMobilized { get; set; }
        public decimal? FinanceInvested { get; set; }
    }
}
