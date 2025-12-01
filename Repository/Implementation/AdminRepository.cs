using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LoanManagement.Database;
using LoanManagement.Models;
using LoanManagement.Repository.Interfaces;

namespace LoanManagement.Repository.Implementation
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetPendingApprovals()
        {
            return await _context.Users
                .Where(u => u.Status == ApprovalStatus.Pending)
                .ToListAsync();
        }

        public async Task ApproveUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            user.Status = ApprovalStatus.Approved;
            user.UpdatedAt = DateTime.UtcNow;

            // If user is LoanOfficer, create LoanOfficer record
            if (user.Role == UserRole.LoanOfficer && !await _context.LoanOfficers.AnyAsync(lo => lo.UserId == userId))
            {
                var officer = new LoanOfficer
                {
                    UserId = userId,
                    EmployeeId = $"LO{DateTime.Now:yyyyMMddHHmmss}",
                    Department = "Loan Processing"
                };
                _context.LoanOfficers.Add(officer);
            }
            // If user is Customer, create Customer record
            else if (user.Role == UserRole.Customer && !await _context.Customers.AnyAsync(c => c.UserId == userId))
            {
                var customer = new Customer
                {
                    UserId = userId,
                    Address = "To be updated",
                    City = "To be updated",
                    State = "To be updated",
                    ZipCode = "00000",
                    DateOfBirth = DateTime.UtcNow.AddYears(-30),
                    SSN = "000-00-0000",
                    AnnualIncome = 0
                };
                _context.Customers.Add(customer);
            }

            await _context.SaveChangesAsync();
        }

        public async Task RejectUser(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            user.Status = ApprovalStatus.Rejected;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _context.Customers
                .Include(c => c.User)
                .Where(c => c.User.Status == ApprovalStatus.Approved)
                .ToListAsync();
        }

        public async Task<Customer> GetCustomerById(int id)
        {
            return await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<LoanOfficer>> GetAllLoanOfficers()
        {
            return await _context.LoanOfficers
                .Include(lo => lo.User)
                .Where(lo => lo.User.Status == ApprovalStatus.Approved)
                .ToListAsync();
        }

        public async Task<LoanOfficer> GetLoanOfficerById(int id)
        {
            return await _context.LoanOfficers
                .Include(lo => lo.User)
                .FirstOrDefaultAsync(lo => lo.Id == id);
        }

        public async Task<IEnumerable<LoanApplication>> GetAllLoanApplications()
        {
            return await _context.LoanApplications
                .Include(la => la.Customer)
                .ThenInclude(c => c.User)
                .ToListAsync();
        }

        public async Task<LoanApplication> GetLoanApplicationById(int id)
        {
            return await _context.LoanApplications
                .Include(la => la.Customer)
                .ThenInclude(c => c.User)
                .FirstOrDefaultAsync(la => la.Id == id);
        }

        public async Task AssignBackgroundVerification(int applicationId, int officerId)
        {
            var verification = await _context.BackgroundVerifications
                .FirstOrDefaultAsync(bv => bv.LoanApplicationId == applicationId);

            if (verification == null)
            {
                verification = new BackgroundVerification
                {
                    LoanApplicationId = applicationId,
                    AssignedOfficerId = officerId,
                    AssignedDate = DateTime.UtcNow,
                    Status = VerificationStatus.InProgress
                };
                _context.BackgroundVerifications.Add(verification);
            }
            else
            {
                verification.AssignedOfficerId = officerId;
                verification.AssignedDate = DateTime.UtcNow;
                verification.Status = VerificationStatus.InProgress;
            }

            await _context.SaveChangesAsync();
        }

        public async Task AssignLoanVerification(int applicationId, int officerId)
        {
            var verification = await _context.LoanVerifications
                .FirstOrDefaultAsync(lv => lv.LoanApplicationId == applicationId);

            if (verification == null)
            {
                verification = new LoanVerification
                {
                    LoanApplicationId = applicationId,
                    AssignedOfficerId = officerId,
                    AssignedDate = DateTime.UtcNow,
                    Status = VerificationStatus.InProgress
                };
                _context.LoanVerifications.Add(verification);
            }
            else
            {
                verification.AssignedOfficerId = officerId;
                verification.AssignedDate = DateTime.UtcNow;
                verification.Status = VerificationStatus.InProgress;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerifications()
        {
            return await _context.BackgroundVerifications
                .Include(bv => bv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Include(bv => bv.AssignedOfficer)
                .ThenInclude(o => o.User)
                .ToListAsync();
        }

        public async Task<BackgroundVerification> GetBackgroundVerificationById(int id)
        {
            return await _context.BackgroundVerifications
                .Include(bv => bv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Include(bv => bv.AssignedOfficer)
                .ThenInclude(o => o.User)
                .FirstOrDefaultAsync(bv => bv.Id == id);
        }

        public async Task UpdateBackgroundVerification(BackgroundVerification verification)
        {
            _context.BackgroundVerifications.Update(verification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBackgroundVerification(int id)
        {
            var verification = await GetBackgroundVerificationById(id);
            if (verification != null)
            {
                _context.BackgroundVerifications.Remove(verification);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<LoanVerification>> GetAllLoanVerifications()
        {
            return await _context.LoanVerifications
                .Include(lv => lv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Include(lv => lv.AssignedOfficer)
                .ThenInclude(o => o.User)
                .ToListAsync();
        }

        public async Task<LoanVerification> GetLoanVerificationById(int id)
        {
            return await _context.LoanVerifications
                .Include(lv => lv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Include(lv => lv.AssignedOfficer)
                .ThenInclude(o => o.User)
                .FirstOrDefaultAsync(lv => lv.Id == id);
        }

        public async Task UpdateLoanVerification(LoanVerification verification)
        {
            _context.LoanVerifications.Update(verification);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteLoanVerification(int id)
        {
            var verification = await GetLoanVerificationById(id);
            if (verification != null)
            {
                _context.LoanVerifications.Remove(verification);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<HelpReport>> GetAllHelpReports()
        {
            return await _context.HelpReports
                .Include(hr => hr.User)
                .OrderByDescending(hr => hr.CreatedAt)
                .ToListAsync();
        }

        public async Task<HelpReport> GetHelpReportById(int id)
        {
            return await _context.HelpReports
                .Include(hr => hr.User)
                .FirstOrDefaultAsync(hr => hr.Id == id);
        }

        public async Task UpdateHelpReport(HelpReport report)
        {
            report.UpdatedAt = DateTime.UtcNow;
            _context.HelpReports.Update(report);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<FeedbackQuestion>> GetAllFeedbackQuestions()
        {
            return await _context.FeedbackQuestions
                .OrderByDescending(fq => fq.CreatedAt)
                .ToListAsync();
        }

        public async Task<FeedbackQuestion> GetFeedbackQuestionById(int id)
        {
            return await _context.FeedbackQuestions.FindAsync(id);
        }

        public async Task<FeedbackQuestion> CreateFeedbackQuestion(FeedbackQuestion question)
        {
            question.CreatedAt = DateTime.UtcNow;
            _context.FeedbackQuestions.Add(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task UpdateFeedbackQuestion(FeedbackQuestion question)
        {
            question.UpdatedAt = DateTime.UtcNow;
            _context.FeedbackQuestions.Update(question);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteFeedbackQuestion(int id)
        {
            var question = await GetFeedbackQuestionById(id);
            if (question != null)
            {
                _context.FeedbackQuestions.Remove(question);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Feedback>> GetAllCustomerFeedback()
        {
            return await _context.Feedbacks
                .Include(f => f.Customer)
                .ThenInclude(c => c.User)
                .Include(f => f.Question)
                .OrderByDescending(f => f.SubmittedAt)
                .ToListAsync();
        }
    }
}