using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
    /// <summary>
    /// The single DB-backed record for one "in-progress" wizard.
    /// All step fields are nullable because the row is created on step 1
    /// and filled in incrementally as the user completes each step.
    /// </summary>
    public class WizardSubmission
    {
        [Key]
        public int Id { get; set; }

        /// <summary>Correlates this DB row with the user's browser session.</summary>
        [Required]
        public Guid WizardId { get; set; }

        public int CurrentStep { get; set; } = 1;
        public bool IsCompleted { get; set; }

        // ---------- Step 1: Personal Info ----------
        [MaxLength(50)]  public string? FirstName { get; set; }
        [MaxLength(50)]  public string? LastName  { get; set; }
        [MaxLength(100)] public string? Email     { get; set; }
        [MaxLength(20)]  public string? Phone     { get; set; }

        // ---------- Step 2: Address Info ----------
        [MaxLength(150)] public string? AddressLine1 { get; set; }
        [MaxLength(150)] public string? AddressLine2 { get; set; }
        [MaxLength(80)]  public string? City         { get; set; }
        [MaxLength(80)]  public string? State        { get; set; }
        [MaxLength(10)]  public string? PostalCode   { get; set; }
        [MaxLength(80)]  public string? Country      { get; set; }

        // ---------- Step 3: Account Info ----------
        [MaxLength(30)]  public string? Username         { get; set; }
        [MaxLength(300)] public string? PasswordHash      { get; set; } // never store plain text
        [MaxLength(200)] public string? SecurityQuestion  { get; set; }
        [MaxLength(200)] public string? SecurityAnswer    { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
