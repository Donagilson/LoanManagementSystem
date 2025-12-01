using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class HelpReport
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Category { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public string Status { get; set; } = "Open";

        public string ResolutionNotes { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public int? ResolvedByAdminId { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
    }
}