using LoanManagement.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagement.Models
{
    public enum LoanType
    {
        Personal,
        Home,
        Car,
        Education,
        Business
    }

    public enum LoanStatus
    {
        Draft,
        Submitted,
        UnderReview,
        BackgroundCheck,
        Approved,
        Rejected,
        Disbursed
    }

    public class LoanApplication
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public LoanType LoanType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }

        [Required]
        public int LoanTermMonths { get; set; }

        [Required]
        public decimal InterestRate { get; set; }

        [Required]
        public string Purpose { get; set; }

        public string Description { get; set; }

        [Required]
        public LoanStatus Status { get; set; } = LoanStatus.Draft;

        [Required]
        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewDate { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public string RejectionReason { get; set; }

        // Navigation properties
        public virtual Customer Customer { get; set; }
        public virtual BackgroundVerification BackgroundVerification { get; set; }
        public virtual LoanVerification LoanVerification { get; set; }
    }
}