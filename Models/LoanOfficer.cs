using LoanManagement.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class LoanOfficer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string EmployeeId { get; set; }

        public string Department { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        public int AssignedVerifications { get; set; } = 0;

        public int CompletedVerifications { get; set; } = 0;

        // Navigation properties
        public virtual User User { get; set; }
        public virtual ICollection<BackgroundVerification> BackgroundVerifications { get; set; }
        public virtual ICollection<LoanVerification> LoanVerifications { get; set; }
    }
}