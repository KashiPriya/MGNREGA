using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
    public abstract class BasePlanningDto
    {
        // Planning
        [Required]
        public decimal StatePlannedUnit { get; set; }

        [Required]
        public decimal BlockTarget { get; set; }

        [Required]
        public decimal GPTarget { get; set; }

        [Required]
        public decimal TotalPlanned { get; set; }

        // Financials
        public decimal EstimatedCost { get; set; }

        public decimal ApprovedAmount { get; set; }

        public decimal ReleasedAmount { get; set; }

        public decimal FinanceMobilized { get; set; }

        public decimal FinanceInvested { get; set; }
    }

    public class CreatePlanningDto : BasePlanningDto
    {
        // Link to Step 1 Entry
        public int EntryId { get; set; }
    }
    public class UpdatePlanningDto : BasePlanningDto
    {
        public int PlanningId { get; set; }

        public int EntryId { get; set; }
    }
    public class PlanningResponseDto : BasePlanningDto
    {
        public int PlanningId { get; set; }

        public int EntryId { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }
    public class PlanningFilterDto
    {
        public int? EntryId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
