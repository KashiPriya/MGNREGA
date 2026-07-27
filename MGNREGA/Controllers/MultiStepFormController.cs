using MGNREGA.Data;
using MGNREGA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace MGNREGA.Controllers
{
    public class MultiStepFormController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string SessionKey = "WizardId";

        public MultiStepFormController(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Finds the in-progress wizard row for this browser session, or creates one.
        /// This is how "resume where you left off" and partial save work.
        /// </summary>
        private async Task<WizardSubmission> GetOrCreateWizardAsync()
        {
            var wizardIdStr = HttpContext.Session.GetString(SessionKey);
            WizardSubmission? entity = null;

            if (!string.IsNullOrEmpty(wizardIdStr) && Guid.TryParse(wizardIdStr, out var wizardId))
            {
                entity = await _db.WizardSubmissions
                    .FirstOrDefaultAsync(w => w.WizardId == wizardId && !w.IsCompleted);
            }

            if (entity == null)
            {
                entity = new WizardSubmission { WizardId = Guid.NewGuid() };
                _db.WizardSubmissions.Add(entity);
                await _db.SaveChangesAsync();
                HttpContext.Session.SetString(SessionKey, entity.WizardId.ToString());
            }

            return entity;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var entity = await GetOrCreateWizardAsync();
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStep1([FromBody] Step1ViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Please fix the highlighted fields.", Errors = ValidationErrors() });

            var entity = await GetOrCreateWizardAsync();
            entity.FirstName = model.FirstName;
            entity.LastName = model.LastName;
            entity.Email = model.Email;
            entity.Phone = model.Phone;
            entity.CurrentStep = Math.Max(entity.CurrentStep, 2);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { Success = true, Message = "Step 1 saved.", Data = new { nextStep = 2 } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStep2([FromBody] Step2ViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Please fix the highlighted fields.", Errors = ValidationErrors() });

            var entity = await GetOrCreateWizardAsync();
            entity.AddressLine1 = model.AddressLine1;
            entity.AddressLine2 = model.AddressLine2;
            entity.City = model.City;
            entity.State = model.State;
            entity.PostalCode = model.PostalCode;
            entity.Country = model.Country;
            entity.CurrentStep = Math.Max(entity.CurrentStep, 3);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { Success = true, Message = "Step 2 saved.", Data = new { nextStep = 3 } });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStep3([FromBody] Step3ViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new ApiResponse { Success = false, Message = "Please fix the highlighted fields.", Errors = ValidationErrors() });

            var entity = await GetOrCreateWizardAsync();
            entity.Username = model.Username;
            entity.PasswordHash = HashPassword(model.Password); // demo hashing only - use Identity/BCrypt in real apps
            entity.SecurityQuestion = model.SecurityQuestion;
            entity.SecurityAnswer = model.SecurityAnswer;
            entity.CurrentStep = Math.Max(entity.CurrentStep, 4);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new ApiResponse { Success = true, Message = "Step 3 saved.", Data = new { nextStep = 4 } });
        }

        [HttpGet]
        public async Task<IActionResult> GetReview()
        {
            var entity = await GetOrCreateWizardAsync();

            var review = new ReviewViewModel
            {
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email,
                Phone = entity.Phone,
                AddressLine1 = entity.AddressLine1,
                AddressLine2 = entity.AddressLine2,
                City = entity.City,
                State = entity.State,
                PostalCode = entity.PostalCode,
                Country = entity.Country,
                Username = entity.Username,
                SecurityQuestion = entity.SecurityQuestion
            };

            return Ok(new ApiResponse { Success = true, Data = review });
        }

        /// <summary>Used when the user navigates back/forward to re-hydrate a step's fields.</summary>
        [HttpGet]
        public async Task<IActionResult> GetStepData(int step)
        {
            var entity = await GetOrCreateWizardAsync();

            object data = step switch
            {
                1 => new { entity.FirstName, entity.LastName, entity.Email, entity.Phone },
                2 => new { entity.AddressLine1, entity.AddressLine2, entity.City, entity.State, entity.PostalCode, entity.Country },
                3 => new { entity.Username, entity.SecurityQuestion },
                _ => new { }
            };

            return Ok(new ApiResponse { Success = true, Data = data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit()
        {
            var entity = await GetOrCreateWizardAsync();

            if (string.IsNullOrEmpty(entity.FirstName) || string.IsNullOrEmpty(entity.AddressLine1) || string.IsNullOrEmpty(entity.Username))
                return BadRequest(new ApiResponse { Success = false, Message = "Please complete all steps before submitting." });

            entity.IsCompleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            HttpContext.Session.Remove(SessionKey);

            return Ok(new ApiResponse { Success = true, Message = "Form submitted successfully." });
        }

        private Dictionary<string, string[]> ValidationErrors()
        {
            return ModelState
                .Where(kvp => kvp.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
        }

        private static string HashPassword(string password)
        {
            // Demo only. In a real app use ASP.NET Core Identity's PasswordHasher<T> or BCrypt.Net.
            return Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password)));
        }
    }
}
