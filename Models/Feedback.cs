using LoanManagement.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        public string Response { get; set; }

        public int Rating { get; set; } // 1-5 scale

        public string Comments { get; set; }

        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Customer Customer { get; set; }
        public virtual FeedbackQuestion Question { get; set; }
    }
}