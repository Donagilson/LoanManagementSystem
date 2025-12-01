using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Role { get; set; } // "Customer" or "LoanOfficer"

        [Required]
        public string PhoneNumber { get; set; }

        // Customer specific fields
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string SSN { get; set; }
        public decimal? AnnualIncome { get; set; }

        // Loan Officer specific fields
        public string EmployeeId { get; set; }
        public string Department { get; set; }
    }
}