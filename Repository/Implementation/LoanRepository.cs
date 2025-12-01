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
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDbContext _context;

        public LoanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LoanApplication>> GetAssignedLoanRequests(int officerId)
        {
            // Get applications where this officer is assigned to background or loan verification
            var backgroundApps = await _context.BackgroundVerifications
                .Where(bv => bv.AssignedOfficerId == officerId)
                .Select(bv => bv.LoanApplication)
                .ToListAsync();

            var loanApps = await _context.LoanVerifications
                .Where(lv => lv.AssignedOfficerId == officerId)
                .Select(lv => lv.LoanApplication)
                .ToListAsync();

            // Combine and remove duplicates
            var allApps = backgroundApps.Concat(loanApps)
                .Distinct()
                .OrderByDescending(la => la.ApplicationDate)
                .ToList();

            return allApps;
        }

        public async Task<IEnumerable<BackgroundVerification>> GetAssignedBackgroundVerifications(int officerId)
        {
            return await _context.BackgroundVerifications
                .Include(bv => bv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Where(bv => bv.AssignedOfficerId == officerId)
                .OrderByDescending(bv => bv.AssignedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanVerification>> GetAssignedLoanVerifications(int officerId)
        {
            return await _context.LoanVerifications
                .Include(lv => lv.LoanApplication)
                .ThenInclude(la => la.Customer)
                .ThenInclude(c => c.User)
                .Where(lv => lv.AssignedOfficerId == officerId)
                .OrderByDescending(lv => lv.AssignedDate)
                .ToListAsync();
        }

        public async Task UpdateBackgroundVerificationDetails(int verificationId, VerificationUpdateDTO updateDto, int officerId)
        {
            var verification = await _context.BackgroundVerifications
                .FirstOrDefaultAsync(bv => bv.Id == verificationId && bv.AssignedOfficerId == officerId);

            if (verification == null)
                throw new Exception("Verification not found or not assigned to you");

            if (string.IsNullOrEmpty(verification.StartDate.ToString()))
                verification.StartDate = DateTime.UtcNow;

            verification.CreditScoreResult = updateDto.CreditScoreResult;
            verification.EmploymentVerification = updateDto.EmploymentVerification;
            verification.CriminalRecordCheck = updateDto.CriminalRecordCheck;
            verification.FinancialHistory = updateDto.FinancialHistory;
            verification.Notes = updateDto.Notes;

            if (Enum.TryParse<VerificationStatus>(updateDto.Status, out var status))
            {
                verification.Status = status;
                if (status == VerificationStatus.Completed || status == VerificationStatus.Failed)
                    verification.CompletionDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateLoanVerificationDetails(int verificationId, VerificationUpdateDTO updateDto, int officerId)
        {
            var verification = await _context.LoanVerifications
                .FirstOrDefaultAsync(lv => lv.Id == verificationId && lv.AssignedOfficerId == officerId);

            if (verification == null)
                throw new Exception("Verification not found or not assigned to you");

            if (string.IsNullOrEmpty(verification.StartDate.ToString()))
                verification.StartDate = DateTime.UtcNow;

            verification.DocumentVerification = updateDto.CreditScoreResult;
            verification.IncomeVerification = updateDto.EmploymentVerification;
            verification.AssetVerification = updateDto.CriminalRecordCheck;
            verification.LiabilityCheck = updateDto.FinancialHistory;
            verification.Notes = updateDto.Notes;

            if (Enum.TryParse<VerificationStatus>(updateDto.Status, out var status))
            {
                verification.Status = status;
                if (status == VerificationStatus.Completed || status == VerificationStatus.Failed)
                    verification.CompletionDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<HelpReport>> GetHelpReports()
        {
            return await _context.HelpReports
                .Where(hr => hr.Status == "Resolved")
                .OrderByDescending(hr => hr.CreatedAt)
                .Take(10)
                .ToListAsync();
        }
    }
}