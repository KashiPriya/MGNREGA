namespace MGNREGA.Models.EntityModel
{
    public class Step3Dto
    {
        public PhysicalProgressDto PhysicalProgress { get; set; } = new();
        public WomenDto Women { get; set; } = new();
        public HouseholdDto Household { get; set; } = new();
        public string? Remarks { get; set; }
    }

    public class PhysicalProgressDto
    {
        public int? TotalHouses { get; set; }
        public int? CompletedHouses { get; set; }
        public int? HousesUnderConstruction { get; set; }
        public int? NotStartedHouses { get; set; }
        public double? ProgressPercentage { get; set; }
    }

    public class WomenDto
    {
        public int? WomenBeneficiaries { get; set; }
        public int? WomenHeadedHouseholds { get; set; }
        public int? SelfHelpGroupMembers { get; set; }
    }

    public class HouseholdDto
    {
        public int? TotalHouseholds { get; set; }
        public int? HouseholdsWithElectricity { get; set; }
        public int? HouseholdsWithToilet { get; set; }
        public int? HouseholdsWithDrinkingWater { get; set; }
        public int? HouseholdsWithLpgConnection { get; set; }
    }


}
