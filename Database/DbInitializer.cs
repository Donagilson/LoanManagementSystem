using Microsoft.EntityFrameworkCore;
using LoanManagement.Database;
using LoanManagement.Models;
using System.Security.Cryptography;
using System.Text;

namespace LoanManagement.Database
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Check if admin exists
            if (!context.Users.Any(u => u.Role == UserRole.Admin))
            {
                // Create default admin
                var adminUser = new User
                {
                    Email = "admin@loanmanagement.com",
                    FirstName = "System",
                    LastName = "Administrator",
                    Role = UserRole.Admin,
                    Status = ApprovalStatus.Approved,
                    PhoneNumber = "1234567890",
                    CreatedAt = DateTime.UtcNow
                };

                // Hash password
                adminUser.PasswordHash = HashPassword("Admin@123");

                context.Users.Add(adminUser);
                context.SaveChanges();

                // Create admin profile
                var admin = new Admin
                {
                    UserId = adminUser.Id,
                    AdminLevel = "Super Admin"
                };

                context.Admins.Add(admin);
                context.SaveChanges();

                // Create sample feedback questions
                var questions = new List<FeedbackQuestion>
                {
                    new FeedbackQuestion
                    {
                        QuestionText = "How would you rate our loan application process?",
                        QuestionType = "Rating",
                        IsActive = true
                    },
                    new FeedbackQuestion
                    {
                        QuestionText = "How satisfied are you with our customer service?",
                        QuestionType = "Rating",
                        IsActive = true
                    },
                    new FeedbackQuestion
                    {
                        QuestionText = "Any suggestions for improvement?",
                        QuestionType = "Text",
                        IsActive = true
                    }
                };

                context.FeedbackQuestions.AddRange(questions);
                context.SaveChanges();
            }
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}