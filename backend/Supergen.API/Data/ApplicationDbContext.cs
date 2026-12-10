using Microsoft.EntityFrameworkCore;
using Supergen.API.Models;


namespace Supergen.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Admin> Admins => Set<Admin>();

        public DbSet<Candidate> Candidates => Set<Candidate>();

        public DbSet<Application> Applications => Set<Application>();

        public DbSet<Video> Videos => Set<Video>();

        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

        public DbSet<Scholarship> Scholarships => Set<Scholarship>();

        public DbSet<Kit> Kits => Set<Kit>();
public DbSet<KitCategory> KitCategories => Set<KitCategory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            modelBuilder.Entity<Candidate>()
                .HasIndex(c => c.Email)
                .IsUnique();

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId);

            modelBuilder.Entity<ActivityLog>()
                .HasOne(a => a.Admin)
                .WithMany()
                .HasForeignKey(a => a.AdminId);

            modelBuilder.Entity<Kit>()
    .HasOne(k => k.Category)
    .WithMany(c => c.Kits)
    .HasForeignKey(k => k.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Kit>()
    .Property(k => k.Price)
    .HasPrecision(18, 2);

modelBuilder.Entity<KitCategory>()
    .HasIndex(c => c.Name)
    .IsUnique();
        }
    }
}