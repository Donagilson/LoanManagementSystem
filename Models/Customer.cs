using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string State { get; set; }

        [Required]
        public string ZipCode { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string SSN { get; set; }

        [Required]
        public decimal AnnualIncome { get; set; }

        public string EmploymentStatus { get; set; }

        public string EmployerName { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual ICollection<LoanApplication> LoanApplications { get; set; }
        public virtual ICollection<Feedback> Feedbacks { get; set; }
    }
}