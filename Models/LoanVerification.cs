using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanVerification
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

        public string DocumentVerification { get; set; }

        public string IncomeVerification { get; set; }

        public string AssetVerification { get; set; }

        public string LiabilityCheck { get; set; }

        public string CollateralVerification { get; set; }

        public string Notes { get; set; }

        // Navigation properties
        public virtual LoanApplication LoanApplication { get; set; }
        public virtual LoanOfficer AssignedOfficer { get; set; }
    }
}