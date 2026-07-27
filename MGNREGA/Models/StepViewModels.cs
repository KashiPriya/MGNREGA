using System.ComponentModel.DataAnnotations;

namespace MGNREGA.Models
{
    // ---------------- Step 1 ----------------
    public class Step1ViewModel
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;
    }

    // ---------------- Step 2 ----------------
    public class Step2ViewModel
    {
        [Required(ErrorMessage = "Address is required.")]
        [StringLength(150)]
        public string AddressLine1 { get; set; } = string.Empty;

        [StringLength(150)]
        public string? AddressLine2 { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(80)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required.")]
        [StringLength(80)]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postal code is required.")]
        [RegularExpression(@"^[A-Za-z0-9\- ]{3,10}$", ErrorMessage = "Enter a valid postal code.")]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(80)]
        public string Country { get; set; } = string.Empty;
    }

    // ---------------- Step 3 ----------------
    public class Step3ViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Username must be 4-30 characters.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Security question is required.")]
        [StringLength(200)]
        public string SecurityQuestion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Security answer is required.")]
        [StringLength(200)]
        public string SecurityAnswer { get; set; } = string.Empty;
    }

    // ---------------- Review (read-only summary) ----------------
    public class ReviewViewModel
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }

        public string? Username { get; set; }
        public string? SecurityQuestion { get; set; }
    }

    // ---------------- Generic API envelope returned to Axios ----------------
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
        public object? Data { get; set; }
    }
}
