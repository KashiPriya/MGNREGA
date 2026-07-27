namespace MGNREGA.Models
{
    public abstract class BaseEntryDto
    {
        public int DistrictId { get; set; }

        public int BlockId { get; set; }

        public int GramPanchayatId { get; set; }

        public int? VillageId { get; set; }

        public int? WardId { get; set; }

        public string FinancialYear { get; set; } = string.Empty;

        public int SchemeId { get; set; }

        public int DepartmentId { get; set; }

        public int UnitId { get; set; }

        public int? SubSchemeId { get; set; }
    }
    public class CreateEntryDto : BaseEntryDto
    {
    }
    public class UpdateEntryDto : BaseEntryDto
    {
        public int Id { get; set; }
    }
    public class EntryResponseDto : BaseEntryDto
    {
        public int Id { get; set; }

        public string DistrictName { get; set; } = string.Empty;

        public string BlockName { get; set; } = string.Empty;

        public string GramPanchayatName { get; set; } = string.Empty;

        public string VillageName { get; set; } = string.Empty;

        public string WardName { get; set; } = string.Empty;

        public string SchemeName { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public string UnitName { get; set; } = string.Empty;

        public string SubSchemeName { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }

    public class EntryFilterDto
    {
        public int? DistrictId { get; set; }

        public int? BlockId { get; set; }

        public int? SchemeId { get; set; }

        public string? FinancialYear { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
