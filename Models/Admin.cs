using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class Admin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string AdminLevel { get; set; } = "Super Admin";

        // Navigation properties
        public virtual User User { get; set; }
    }
}