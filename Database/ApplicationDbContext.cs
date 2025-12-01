using Microsoft.EntityFrameworkCore;
using LoanManagement.Models;

namespace LoanManagement.Database
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<LoanOfficer> LoanOfficers { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<LoanApplication> LoanApplications { get; set; }
        public DbSet<BackgroundVerification> BackgroundVerifications { get; set; }
        public DbSet<LoanVerification> LoanVerifications { get; set; }
        public DbSet<HelpReport> HelpReports { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<FeedbackQuestion> FeedbackQuestions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.UserId)
                .IsUnique();

            modelBuilder.Entity<LoanOfficer>()
                .HasIndex(lo => lo.UserId)
                .IsUnique();

            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.UserId)
                .IsUnique();

            modelBuilder.Entity<LoanApplication>()
                .HasIndex(la => la.CustomerId);

            modelBuilder.Entity<BackgroundVerification>()
                .HasIndex(bv => bv.LoanApplicationId)
                .IsUnique();

            modelBuilder.Entity<LoanVerification>()
                .HasIndex(lv => lv.LoanApplicationId)
                .IsUnique();

            // Configure one-to-one relationships
            modelBuilder.Entity<User>()
                .HasOne(u => u.Customer)
                .WithOne(c => c.User)
                .HasForeignKey<Customer>(c => c.UserId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.LoanOfficer)
                .WithOne(lo => lo.User)
                .HasForeignKey<LoanOfficer>(lo => lo.UserId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Admin)
                .WithOne(a => a.User)
                .HasForeignKey<Admin>(a => a.UserId);

            // Configure one-to-many relationships
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.LoanApplications)
                .WithOne(la => la.Customer)
                .HasForeignKey(la => la.CustomerId);

            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.BackgroundVerification)
                .WithOne(bv => bv.LoanApplication)
                .HasForeignKey<BackgroundVerification>(bv => bv.LoanApplicationId);

            modelBuilder.Entity<LoanApplication>()
                .HasOne(la => la.LoanVerification)
                .WithOne(lv => lv.LoanApplication)
                .HasForeignKey<LoanVerification>(lv => lv.LoanApplicationId);
        }
    }
}