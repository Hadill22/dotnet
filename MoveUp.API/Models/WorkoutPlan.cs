using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoveUp.API.Models
{
    public class WorkoutPlan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int CoachId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string? Description { get; set; }

        [Column(TypeName = "text")]
        public string Exercises { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Schedule { get; set; } = string.Empty;

        public int DurationWeeks { get; set; } = 4;

        [MaxLength(50)]
        public string Difficulty { get; set; } = "Intermediate";

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        [ForeignKey("CoachId")]
        public User Coach { get; set; } = null!;
    }
}