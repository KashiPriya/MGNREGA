using MGNREGA.Models.EntityModel;

namespace MGNREGA.Models.ViewModel
{
    public class PhysicalProgressWomenHouseholdVM
    {
        public PhysicalProgressDto PhysicalProgress { get; set; } = new();
        public WomenDto Women { get; set; } = new();
        public HouseholdDto Household { get; set; } = new();
        public string? Remarks { get; set; }
    }
}
