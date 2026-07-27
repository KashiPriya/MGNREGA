using MGNREGA.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MGNREGA.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<WizardSubmission> WizardSubmissions => Set<WizardSubmission>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WizardSubmission>()
                .HasIndex(w => w.WizardId);

            base.OnModelCreating(modelBuilder);
        }

    }
}
