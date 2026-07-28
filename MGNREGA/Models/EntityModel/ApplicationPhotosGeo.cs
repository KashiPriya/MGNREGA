using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace MGNREGA.Models.EntityModel;


[Table("ApplicationGeo")]
public class ApplicationGeo
{
    [Key]
    public int GeoId { get; set; }

    public int ApplicationId { get; set; }

    [Column(TypeName = "decimal(10,7)")]
    public decimal? GpsLat { get; set; }

    [Column(TypeName = "decimal(10,7)")]
    public decimal? GpsLng { get; set; }

    public bool GpsCaptured { get; set; }


    //[ForeignKey(nameof(ApplicationId))]
    //public Application Application { get; set; } = null!;
}


[Table("ApplicationPhotos")]
public class ApplicationPhoto
{
    [Key]
    public int PhotoId { get; set; }


    public int ApplicationId { get; set; }


    [MaxLength(50)]
    public string PhotoType { get; set; } = string.Empty;
    // BEFORE_WORK
    // DURING_WORK
    // COMPLETED_WORK


    [MaxLength(500)]
    public string PhotoPath { get; set; } = string.Empty;


    public DateTime UploadedOn { get; set; } = DateTime.Now;


    //[ForeignKey(nameof(ApplicationId))]
    //public Application Application { get; set; } = null!;
}




/*
[Table("ApplicationPhotosGeo")]
public class ApplicationPhotosGeo
{
    [Key]
    public int ApplicationId { get; set; }


    // GPS Information
    [Column(TypeName = "decimal(10,7)")]
    public decimal? GpsLat { get; set; }

    [Column(TypeName = "decimal(10,7)")]
    public decimal? GpsLng { get; set; }

    public bool GpsCaptured { get; set; }


    // Photos
    [MaxLength(500)]
    public string? PhotoBeforeWork { get; set; }

    [MaxLength(500)]
    public string? PhotoDuringWork { get; set; }

    [MaxLength(500)]
    public string? PhotoCompletedWork { get; set; }


    // Remarks / Issues
    [MaxLength(1000)]
    public string? Remarks { get; set; }

    [MaxLength(1000)]
    public string? Issue { get; set; }

    [MaxLength(1000)]
    public string? ReasonForDelay { get; set; }

    [MaxLength(1000)]
    public string? NextAction { get; set; }


    // Navigation
    [ForeignKey(nameof(ApplicationId))]
    public Application Application { get; set; } = null!;
}
*/