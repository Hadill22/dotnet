using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoveUp.API.Models
{
    public class CoachProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [MaxLength(100)]
        public string? Specialization { get; set; }

        public int YearsOfExperience { get; set; } = 0;

        [Column(TypeName = "text")]
        public string? Bio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal HourlyRate { get; set; } = 0;

        [Column(TypeName = "text")]
        public string? Certifications { get; set; }

        public bool IsAvailable { get; set; } = false;

        // Relations
        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}