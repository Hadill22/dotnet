using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoveUp.API.Models
{
    public class MealPlan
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
        public string Monday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Tuesday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Wednesday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Thursday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Friday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Saturday { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string Sunday { get; set; } = string.Empty;

        public int CaloriesPerDay { get; set; }

        [Column(TypeName = "text")]
        public string Macronutrients { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public string? DietaryRestrictions { get; set; }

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