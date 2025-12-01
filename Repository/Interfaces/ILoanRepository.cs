using System.Collections.Generic;
using System.Threading.Tasks;
using LoanManagement.Models;
using LoanManagement.DTOs;

namespace LoanManagement.Repository.Interfaces
{
    public interface ILoanRepository
    {
        // For Loan Officers
        Task<IEnumerable<LoanApplication>> GetAssignedLoanRequests(int officerId);
        Task<IEnumerable<BackgroundVerification>> GetAssignedBackgroundVerifications(int officerId);
        Task<IEnumerable<LoanVerification>> GetAssignedLoanVerifications(int officerId);

        // Verification Updates
        Task UpdateBackgroundVerificationDetails(int verificationId, VerificationUpdateDTO updateDto, int officerId);
        Task UpdateLoanVerificationDetails(int verificationId, VerificationUpdateDTO updateDto, int officerId);

        // Help Reports
        Task<IEnumerable<HelpReport>> GetHelpReports();
    }
}