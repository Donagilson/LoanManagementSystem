using System.Collections.Generic;
using System.Threading.Tasks;
using LoanManagement.Models;
using LoanManagement.DTOs;

namespace LoanManagement.Repository.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> GetCustomerProfile(int userId);
        Task UpdateCustomerProfile(Customer customer);

        // Loan Applications
        Task<LoanApplication> CreateLoanApplication(LoanApplication application);
        Task<IEnumerable<LoanApplication>> GetCustomerLoanApplications(int customerId);
        Task<LoanApplication> GetLoanApplicationDetails(int applicationId, int customerId);

        // Help Section
        Task<IEnumerable<HelpReport>> GetHelpSection();
        Task<HelpReport> CreateHelpReport(HelpReport report);

        // Feedback
        Task<Feedback> SubmitFeedback(Feedback feedback);
        Task<IEnumerable<FeedbackQuestion>> GetActiveFeedbackQuestions();
    }
}