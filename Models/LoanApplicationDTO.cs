using System.ComponentModel.DataAnnotations;

namespace LoanManagement.DTOs
{
    public class LoanApplicationDTO
    {
        [Required]
        public string LoanType { get; set; }

        [Required]
        [Range(1000, 1000000)]
        public decimal LoanAmount { get; set; }

        [Required]
        [Range(12, 360)]
        public int LoanTermMonths { get; set; }

        [Required]
        public string Purpose { get; set; }

        public string Description { get; set; }
    }
}