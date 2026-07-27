using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
    public abstract class BasePhotoGeoDto
    {
        #region GPS Location

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public DateTime? GeoCapturedOn { get; set; }

        #endregion

        #region Geo Tagged Photos

        // Before Work
        public IFormFile? BeforeWorkPhoto { get; set; }

        // During Work
        public IFormFile? DuringWorkPhoto { get; set; }

        // Completed Work
        public IFormFile? CompletedWorkPhoto { get; set; }

        #endregion

        #region Remarks

        [StringLength(1000)]
        public string? Remarks { get; set; }

        [StringLength(1000)]
        public string? Issue { get; set; }

        [StringLength(1000)]
        public string? ReasonForDelay { get; set; }

        [StringLength(500)]
        public string? NextAction { get; set; }

        #endregion
    }
    public class CreatePhotoGeoDto : BasePhotoGeoDto
    {
        public int EntryId { get; set; }
    }
    public class UpdatePhotoGeoDto : BasePhotoGeoDto
    {
        public int PhotoGeoId { get; set; }

        public int EntryId { get; set; }
    }
    public class PhotoGeoResponseDto : BasePhotoGeoDto
    {
        public int PhotoGeoId { get; set; }

        public int EntryId { get; set; }

        // Saved file paths
        public string? BeforeWorkPhotoPath { get; set; }

        public string? DuringWorkPhotoPath { get; set; }

        public string? CompletedWorkPhotoPath { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }
    public class PhotoGeoFilterDto
    {
        public int? EntryId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

}
