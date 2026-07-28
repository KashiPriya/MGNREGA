using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace MGNREGA.Models.EntityModel;


[Table("ApplicationAssets")]
public class ApplicationAsset
{
    [Key]
    public int AssetId { get; set; }

    public int ApplicationId { get; set; }

    [Required]
    [MaxLength(100)]
    public string AssetType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? SurveyNo { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AreaAcre { get; set; }

    public DateTime? CompletionDate { get; set; }


    // Navigation
    //[ForeignKey(nameof(ApplicationId))]
    //public Application Application { get; set; } = null!;


    public ICollection<ApplicationBeneficiary> Beneficiaries { get; set; }
        = new List<ApplicationBeneficiary>();
}



[Table("ApplicationBeneficiaries")]
public class ApplicationBeneficiary
{
    [Key]
    public int BeneficiaryId { get; set; }


    public int AssetId { get; set; }


    [Required]
    [MaxLength(200)]
    public string BeneficiaryName { get; set; } = string.Empty;


    [MaxLength(200)]
    public string? FatherHusband { get; set; }


    [MaxLength(15)]
    public string? Mobile { get; set; }


    [MaxLength(12)]
    public string? Aadhaar { get; set; }


    [MaxLength(50)]
    public string? Category { get; set; }


    [MaxLength(20)]
    public string? Gender { get; set; }


    [MaxLength(500)]
    public string? Address { get; set; }


    // Navigation
    [ForeignKey(nameof(AssetId))]
    public ApplicationAsset Asset { get; set; } = null!;
}




/*
[Table("ApplicationAssetBeneficiary")]
public class ApplicationAssetBeneficiary
{
    [Key]
    public int ApplicationId { get; set; }

    // Asset Information
    [MaxLength(50)]
    public string? AssetId { get; set; }

    [MaxLength(100)]
    public string? AssetType { get; set; }

    [MaxLength(50)]
    public string? SurveyNo { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? AreaAcre { get; set; }

    public DateTime? CompletionDate { get; set; }

    // Beneficiary Information
    [MaxLength(200)]
    public string? BeneficiaryName { get; set; }

    [MaxLength(200)]
    public string? FatherHusband { get; set; }

    [MaxLength(15)]
    public string? Mobile { get; set; }

    [MaxLength(12)]
    public string? Aadhaar { get; set; }

    [MaxLength(50)]
    public string? Category { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    // Navigation Property
    [ForeignKey(nameof(ApplicationId))]
    public virtual Application Application { get; set; } = null!;
}
*/