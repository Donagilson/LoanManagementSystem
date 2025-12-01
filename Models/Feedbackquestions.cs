using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class FeedbackQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string QuestionText { get; set; }

        [Required]
        public string QuestionType { get; set; } // "Rating", "Text", "MultipleChoice"

        public string Options { get; set; } // JSON string for multiple choice options

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedByAdminId { get; set; }

        // Navigation properties
        public virtual ICollection<Feedback> Feedbacks { get; set; }
    }
}