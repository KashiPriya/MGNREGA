//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace MGNREGA.Models.EntityModel
//{
//    // ---------- STEP 1: Basic ----------
//    public class BasicInfo
//    {
//        public string District { get; set; }
//        public string Block { get; set; }
//        public string GramPanchayat { get; set; }
//        public string Village { get; set; }
//        public string Ward { get; set; }
//        public string FinancialYear { get; set; }
//        public string Scheme { get; set; }
//        public string Department { get; set; }
//        public string Unit { get; set; }
//        public string SubScheme { get; set; }
//    }


//    /*
//     * public class Step1BasicInfoViewModel
//{
//    public int ApplicationId { get; set; }

//    public string SchemeName { get; set; }

//    public string BeneficiaryName { get; set; }

//    public string Village { get; set; }

//    public string District { get; set; }
//}
//     * 
//     */
//}





using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MGNREGA.Models.EntityModel
{
    [Table("BasicInfo")]
    public class BasicInfo
    {
        [Key]
        public long BasicInfoId { get; set; }


        // Foreign Key
        [Required]
        [MaxLength(64)]
        public string EntryId { get; set; } = string.Empty;


        // STEP 1: Basic Information

        [MaxLength(100)]
        public string? District { get; set; }


        [MaxLength(100)]
        public string? Block { get; set; }


        [MaxLength(150)]
        public string? GramPanchayat { get; set; }


        [MaxLength(150)]
        public string? Village { get; set; }


        [MaxLength(30)]
        public string? Ward { get; set; }


        [MaxLength(20)]
        public string? FinancialYear { get; set; }


        [MaxLength(100)]
        public string? Scheme { get; set; }


        [MaxLength(150)]
        public string? Department { get; set; }


        [MaxLength(50)]
        public string? Unit { get; set; }


        [MaxLength(150)]
        public string? SubScheme { get; set; }


        //// Navigation Property
        //[ForeignKey(nameof(EntryId))]
        //public virtual Application Entry { get; set; } = null!;




    }
}