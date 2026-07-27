using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
   

    public abstract class BaseProgressDto
    {
        #region Physical Progress

        [Required]
        public int Planned { get; set; }

        [Required]
        public int Sanctioned { get; set; }

        [Required]
        public int Completed { get; set; }

        [Required]
        public int Ongoing { get; set; }

        public int Pending { get; set; }

        public int Rejected { get; set; }

        #endregion

        #region Women Beneficiary

        public int AssetsInWomenName { get; set; }

        public decimal WomenPercentage { get; set; }

        [StringLength(100)]
        public string? SHGName { get; set; }

        public int FemaleBeneficiaries { get; set; }

        #endregion

        #region Household

        public int TotalHHBenefited { get; set; }

        public int SCHH { get; set; }

        public int STHH { get; set; }

        public int OBCHH { get; set; }

        public int GeneralHH { get; set; }

        public int SmallFarmer { get; set; }

        public int Marginal { get; set; }

        public int Landless { get; set; }

        #endregion
    }
    public class CreateProgressDto : BaseProgressDto
    {
        public int EntryId { get; set; }
    }
    public class UpdateProgressDto : BaseProgressDto
    {
        public int ProgressId { get; set; }

        public int EntryId { get; set; }
    }
    public class ProgressResponseDto : BaseProgressDto
    {
        public int ProgressId { get; set; }

        public int EntryId { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }
    public class ProgressFilterDto
    {
        public int? EntryId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

}
