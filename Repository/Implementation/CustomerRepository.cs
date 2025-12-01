using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LoanManagement.Database;
using LoanManagement.Models;
using LoanManagement.DTOs;
using LoanManagement.Repository.Interfaces;

namespace LoanManagement.Repository.Implementation
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> GetCustomerProfile(int userId)
        {
            return await _context.Customers
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task UpdateCustomerProfile(Customer customer)
        {
            customer.User.UpdatedAt = DateTime.UtcNow;
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<LoanApplication> CreateLoanApplication(LoanApplication application)
        {
            application.ApplicationDate = DateTime.UtcNow;
            application.Status = LoanStatus.Submitted;

            _context.LoanApplications.Add(application);

            // Create background verification record
            var backgroundVerification = new BackgroundVerification
            {
                LoanApplicationId = application.Id,
                Status = VerificationStatus.Pending
            };
            _context.BackgroundVerifications.Add(backgroundVerification);

            // Create loan verification record
            var loanVerification = new LoanVerification
            {
                LoanApplicationId = application.Id,
                Status = VerificationStatus.Pending
            };
            _context.LoanVerifications.Add(loanVerification);

            await _context.SaveChangesAsync();

            return application;
        }

        public async Task<IEnumerable<LoanApplication>> GetCustomerLoanApplications(int customerId)
        {
            return await _context.LoanApplications
                .Where(la => la.CustomerId == customerId)
                .OrderByDescending(la => la.ApplicationDate)
                .ToListAsync();
        }

        public async Task<LoanApplication> GetLoanApplicationDetails(int applicationId, int customerId)
        {
            return await _context.LoanApplications
                .Include(la => la.BackgroundVerification)
                .Include(la => la.LoanVerification)
                .FirstOrDefaultAsync(la => la.Id == applicationId && la.CustomerId == customerId);
        }

        public async Task<IEnumerable<HelpReport>> GetHelpSection()
        {
            return await _context.HelpReports
                .Where(hr => hr.Status == "Resolved")
                .OrderByDescending(hr => hr.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task<HelpReport> CreateHelpReport(HelpReport report)
        {
            report.CreatedAt = DateTime.UtcNow;
            report.Status = "Open";

            _context.HelpReports.Add(report);
            await _context.SaveChangesAsync();

            return report;
        }

        public async Task<Feedback> SubmitFeedback(Feedback feedback)
        {
            feedback.SubmittedAt = DateTime.UtcNow;
            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();
            return feedback;
        }

        public async Task<IEnumerable<FeedbackQuestion>> GetActiveFeedbackQuestions()
        {
            return await _context.FeedbackQuestions
                .Where(fq => fq.IsActive)
                .ToListAsync();
        }
    }
}