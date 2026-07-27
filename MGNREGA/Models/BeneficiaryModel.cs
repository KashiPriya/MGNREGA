using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
    public abstract class BaseBeneficiaryDto
    {
        #region Asset Information

        [Required]
        [StringLength(50)]
        public string AssetId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string AssetType { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SurveyNumber { get; set; }

        public decimal AreaInAcre { get; set; }

        public DateTime? CompletionDate { get; set; }

        #endregion

        #region Beneficiary

        [Required]
        [StringLength(150)]
        public string BeneficiaryName { get; set; } = string.Empty;

        [StringLength(150)]
        public string? FatherOrHusbandName { get; set; }

        [Phone]
        [StringLength(10)]
        public string? MobileNumber { get; set; }

        [StringLength(12)]
        public string? AadhaarNumber { get; set; }

      //  public CategoryType Category { get; set; }

      //  public GenderType Gender { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        #endregion
    }

    public class CreateBeneficiaryDto : BaseBeneficiaryDto
    {
        public int EntryId { get; set; }
    }
    public class UpdateBeneficiaryDto : BaseBeneficiaryDto
    {
        public int BeneficiaryId { get; set; }

        public int EntryId { get; set; }
    }
    public class BeneficiaryResponseDto : BaseBeneficiaryDto
    {
        public int BeneficiaryId { get; set; }

        public int EntryId { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }

    public class BeneficiaryFilterDto
    {
        public int? EntryId { get; set; }

        public string? BeneficiaryName { get; set; }

        public string? MobileNumber { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public enum GenderType
    {
        Male = 1,
        Female = 2,
        Other = 3
    }

    public enum CategoryType
    {
        General = 1,
        OBC = 2,
        SC = 3,
        ST = 4
    }
}
