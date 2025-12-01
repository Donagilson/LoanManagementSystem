using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public enum VerificationStatus
    {
        Pending,
        InProgress,
        Completed,
        Failed
    }

    public class BackgroundVerification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int LoanApplicationId { get; set; }

        public int? AssignedOfficerId { get; set; }

        [Required]
        public VerificationStatus Status { get; set; } = VerificationStatus.Pending;

        public DateTime? AssignedDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? CompletionDate { get; set; }

        public string CreditScoreResult { get; set; }

        public string EmploymentVerification { get; set; }

        public string CriminalRecordCheck { get; set; }

        public string FinancialHistory { get; set; }

        public string Notes { get; set; }

        // Navigation properties
        public virtual LoanApplication LoanApplication { get; set; }
        public virtual LoanOfficer AssignedOfficer { get; set; }
    }
}