namespace MGNREGA.Models.EntityModel
{
    public class Application
    {
        public int ApplicationId { get; set; }
        public byte CurrentStep { get; set; }
        public bool IsFinal { get; set; } = false;
        public string Status { get; set; } = "Draft";
        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? SubmittedOn { get; set; }
    }
}
