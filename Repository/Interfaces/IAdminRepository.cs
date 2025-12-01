using System.Collections.Generic;
using System.Threading.Tasks;
using LoanManagement.Models;

namespace LoanManagement.Repository.Interfaces
{
    public interface IAdminRepository
    {
        // User Management
        Task<IEnumerable<User>> GetPendingApprovals();
        Task ApproveUser(int userId);
        Task RejectUser(int userId);

        // Customer Management
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task<Customer> GetCustomerById(int id);

        // Loan Officer Management
        Task<IEnumerable<LoanOfficer>> GetAllLoanOfficers();
        Task<LoanOfficer> GetLoanOfficerById(int id);

        // Loan Applications
        Task<IEnumerable<LoanApplication>> GetAllLoanApplications();
        Task<LoanApplication> GetLoanApplicationById(int id);

        // Verification Assignment
        Task AssignBackgroundVerification(int applicationId, int officerId);
        Task AssignLoanVerification(int applicationId, int officerId);

        // Background Verification
        Task<IEnumerable<BackgroundVerification>> GetAllBackgroundVerifications();
        Task<BackgroundVerification> GetBackgroundVerificationById(int id);
        Task UpdateBackgroundVerification(BackgroundVerification verification);
        Task DeleteBackgroundVerification(int id);

        // Loan Verification
        Task<IEnumerable<LoanVerification>> GetAllLoanVerifications();
        Task<LoanVerification> GetLoanVerificationById(int id);
        Task UpdateLoanVerification(LoanVerification verification);
        Task DeleteLoanVerification(int id);

        // Help Reports
        Task<IEnumerable<HelpReport>> GetAllHelpReports();
        Task<HelpReport> GetHelpReportById(int id);
        Task UpdateHelpReport(HelpReport report);

        // Feedback Questions
        Task<IEnumerable<FeedbackQuestion>> GetAllFeedbackQuestions();
        Task<FeedbackQuestion> GetFeedbackQuestionById(int id);
        Task<FeedbackQuestion> CreateFeedbackQuestion(FeedbackQuestion question);
        Task UpdateFeedbackQuestion(FeedbackQuestion question);
        Task DeleteFeedbackQuestion(int id);

        // Customer Feedback
        Task<IEnumerable<Feedback>> GetAllCustomerFeedback();
    }
}