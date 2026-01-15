using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoveUp.API.Data;
using MoveUp.API.Models;

namespace MoveUp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Coach,Admin")]
    public class CoachesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CoachesController> _logger;

        public CoachesController(ApplicationDbContext context, ILogger<CoachesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/coaches/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetCoachProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var coach = await _context.CoachProfiles
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (coach == null)
                    return NotFound(new { message = "Profil coach non trouvé" });

                return Ok(new
                {
                    coach.Id,
                    coach.UserId,
                    coach.Specialization,
                    coach.YearsOfExperience,
                    coach.Bio,
                    coach.HourlyRate,
                    coach.Certifications,
                    coach.IsAvailable,
                    User = new
                    {
                        coach.User.FirstName,
                        coach.User.LastName,
                        coach.User.Email,
                        coach.User.PhoneNumber,
                        coach.User.IsApproved
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du profil coach");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // PUT: api/coaches/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateCoachProfile([FromBody] UpdateCoachProfileDto dto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var coach = await _context.CoachProfiles
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (coach == null)
                    return NotFound(new { message = "Profil coach non trouvé" });

                // Mettre à jour les champs
                if (!string.IsNullOrEmpty(dto.Specialization))
                    coach.Specialization = dto.Specialization;
                
                if (dto.YearsOfExperience.HasValue)
                    coach.YearsOfExperience = dto.YearsOfExperience.Value;
                
                if (!string.IsNullOrEmpty(dto.Bio))
                    coach.Bio = dto.Bio;
                
                if (dto.HourlyRate.HasValue)
                    coach.HourlyRate = dto.HourlyRate.Value;
                
                if (!string.IsNullOrEmpty(dto.Certifications))
                    coach.Certifications = dto.Certifications;
                
                if (dto.IsAvailable.HasValue)
                    coach.IsAvailable = dto.IsAvailable.Value;

                coach.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Profil coach mis à jour avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour du profil coach");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/my-clients
        [HttpGet("my-clients")]
        public async Task<IActionResult> GetMyClients()
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                // Trouver tous les utilisateurs qui ont ce coach assigné
                var clients = await _context.Users
                    .Where(u => u.CoachId == coachId)
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.PhoneNumber,
                        u.DateOfBirth,
                        u.Gender,
                        u.Height,
                        u.Weight,
                        u.FitnessGoals,
                        WorkoutPlans = _context.WorkoutPlans
                            .Where(wp => wp.UserId == u.Id && wp.CoachId == coachId)
                            .Count(),
                        MealPlans = _context.MealPlans
                            .Where(mp => mp.UserId == u.Id && mp.CoachId == coachId)
                            .Count(),
                        LastWorkoutPlan = _context.WorkoutPlans
                            .Where(wp => wp.UserId == u.Id && wp.CoachId == coachId)
                            .OrderByDescending(wp => wp.CreatedAt)
                            .Select(wp => wp.Title)
                            .FirstOrDefault(),
                        LastMealPlan = _context.MealPlans
                            .Where(mp => mp.UserId == u.Id && mp.CoachId == coachId)
                            .OrderByDescending(mp => mp.CreatedAt)
                            .Select(mp => mp.Title)
                            .FirstOrDefault()
                    })
                    .ToListAsync();

                return Ok(clients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des clients");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/client/{userId}
        [HttpGet("client/{userId}")]
        public async Task<IActionResult> GetClientDetails(int userId)
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                // Vérifier que ce client appartient bien à ce coach
                var client = await _context.Users
                    .Where(u => u.Id == userId && u.CoachId == coachId)
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.PhoneNumber,
                        u.DateOfBirth,
                        u.Gender,
                        u.Height,
                        u.Weight,
                        u.FitnessGoals,
                        Subscription = u.Subscription != null ? new
                        {
                            u.Subscription.PlanName,
                            u.Subscription.StartDate,
                            u.Subscription.EndDate,
                            u.Subscription.IsActive
                        } : null
                    })
                    .FirstOrDefaultAsync();

                if (client == null)
                    return NotFound(new { message = "Client non trouvé ou non autorisé" });

                return Ok(client);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des détails client");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/workout-plans
        [HttpGet("workout-plans")]
        public async Task<IActionResult> GetCoachWorkoutPlans()
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plans = await _context.WorkoutPlans
                    .Where(wp => wp.CoachId == coachId)
                    .Include(wp => wp.User)
                    .OrderByDescending(wp => wp.CreatedAt)
                    .Select(wp => new
                    {
                        wp.Id,
                        wp.Title,
                        wp.Description,
                        wp.Difficulty,
                        wp.DurationWeeks,
                        wp.CreatedAt,
                        Client = new
                        {
                            wp.User.Id,
                            Name = $"{wp.User.FirstName} {wp.User.LastName}",
                            wp.User.Email
                        }
                    })
                    .ToListAsync();

                return Ok(plans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des plans d'entraînement");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/meal-plans
        [HttpGet("meal-plans")]
        public async Task<IActionResult> GetCoachMealPlans()
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plans = await _context.MealPlans
                    .Where(mp => mp.CoachId == coachId)
                    .Include(mp => mp.User)
                    .OrderByDescending(mp => mp.CreatedAt)
                    .Select(mp => new
                    {
                        mp.Id,
                        mp.Title,
                        mp.Description,
                        mp.CaloriesPerDay,
                        mp.CreatedAt,
                        Client = new
                        {
                            mp.User.Id,
                            Name = $"{mp.User.FirstName} {mp.User.LastName}",
                            mp.User.Email
                        }
                    })
                    .ToListAsync();

                return Ok(plans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des plans nutritionnels");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // POST: api/coaches/workout-plan
        [HttpPost("workout-plan")]
        public async Task<IActionResult> CreateWorkoutPlanForClient([FromBody] CreateWorkoutPlanForClientDto dto)
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                // Vérifier que le client existe et appartient à ce coach
                var client = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == dto.UserId && u.CoachId == coachId);

                if (client == null)
                    return NotFound(new { message = "Client non trouvé ou non autorisé" });

                var plan = new WorkoutPlan
                {
                    UserId = dto.UserId,
                    CoachId = coachId,
                    Title = dto.Title,
                    Description = dto.Description,
                    Exercises = dto.Exercises,
                    Schedule = dto.Schedule,
                    DurationWeeks = dto.DurationWeeks,
                    Difficulty = dto.Difficulty,
                    CreatedAt = DateTime.UtcNow
                };

                _context.WorkoutPlans.Add(plan);
                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = "Plan d'entraînement créé avec succès", 
                    planId = plan.Id 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du plan d'entraînement");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // POST: api/coaches/meal-plan
        [HttpPost("meal-plan")]
        public async Task<IActionResult> CreateMealPlanForClient([FromBody] CreateMealPlanForClientDto dto)
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                // Vérifier que le client existe et appartient à ce coach
                var client = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == dto.UserId && u.CoachId == coachId);

                if (client == null)
                    return NotFound(new { message = "Client non trouvé ou non autorisé" });

                var plan = new MealPlan
                {
                    UserId = dto.UserId,
                    CoachId = coachId,
                    Title = dto.Title,
                    Description = dto.Description,
                    Monday = dto.Monday,
                    Tuesday = dto.Tuesday,
                    Wednesday = dto.Wednesday,
                    Thursday = dto.Thursday,
                    Friday = dto.Friday,
                    Saturday = dto.Saturday,
                    Sunday = dto.Sunday,
                    CaloriesPerDay = dto.CaloriesPerDay,
                    Macronutrients = dto.Macronutrients,
                    DietaryRestrictions = dto.DietaryRestrictions,
                    CreatedAt = DateTime.UtcNow
                };

                _context.MealPlans.Add(plan);
                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = "Plan nutritionnel créé avec succès", 
                    planId = plan.Id 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du plan nutritionnel");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // PUT: api/coaches/workout-plan/{id}
        [HttpPut("workout-plan/{id}")]
        public async Task<IActionResult> UpdateWorkoutPlan(int id, [FromBody] UpdateWorkoutPlanDto dto)
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plan = await _context.WorkoutPlans
                    .FirstOrDefaultAsync(wp => wp.Id == id && wp.CoachId == coachId);

                if (plan == null)
                    return NotFound(new { message = "Plan d'entraînement non trouvé" });

                if (!string.IsNullOrEmpty(dto.Title))
                    plan.Title = dto.Title;
                
                if (!string.IsNullOrEmpty(dto.Description))
                    plan.Description = dto.Description;
                
                if (!string.IsNullOrEmpty(dto.Exercises))
                    plan.Exercises = dto.Exercises;
                
                if (!string.IsNullOrEmpty(dto.Schedule))
                    plan.Schedule = dto.Schedule;
                
                if (dto.DurationWeeks.HasValue)
                    plan.DurationWeeks = dto.DurationWeeks.Value;
                
                if (!string.IsNullOrEmpty(dto.Difficulty))
                    plan.Difficulty = dto.Difficulty;

                plan.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Plan d'entraînement mis à jour avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour du plan d'entraînement");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // DELETE: api/coaches/workout-plan/{id}
        [HttpDelete("workout-plan/{id}")]
        public async Task<IActionResult> DeleteWorkoutPlan(int id)
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plan = await _context.WorkoutPlans
                    .FirstOrDefaultAsync(wp => wp.Id == id && wp.CoachId == coachId);

                if (plan == null)
                    return NotFound(new { message = "Plan d'entraînement non trouvé" });

                _context.WorkoutPlans.Remove(plan);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Plan d'entraînement supprimé avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression du plan d'entraînement");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/available (public)
        [HttpGet("available")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAvailableCoaches()
        {
            try
            {
                var coaches = await _context.CoachProfiles
                    .Include(c => c.User)
                    .Where(c => c.IsAvailable && c.User.IsApproved)
                    .Select(c => new
                    {
                        c.Id,
                        UserId = c.User.Id,
                        CoachName = $"{c.User.FirstName} {c.User.LastName}",
                        c.Specialization,
                        c.YearsOfExperience,
                        c.Bio,
                        c.HourlyRate,
                        c.Certifications,
                        c.IsAvailable,
                        TotalClients = _context.Users.Count(u => u.CoachId == c.UserId),
                        Rating = 4.5 // À implémenter avec un système de notation
                    })
                    .ToListAsync();

                return Ok(coaches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des coachs disponibles");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/coaches/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetCoachStats()
        {
            try
            {
                var coachId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var totalClients = await _context.Users
                    .CountAsync(u => u.CoachId == coachId);
                
                var activeWorkoutPlans = await _context.WorkoutPlans
                    .CountAsync(wp => wp.CoachId == coachId);
                
                var activeMealPlans = await _context.MealPlans
                    .CountAsync(mp => mp.CoachId == coachId);
                
                var recentActivity = await _context.WorkoutPlans
                    .Where(wp => wp.CoachId == coachId && wp.CreatedAt >= DateTime.UtcNow.AddDays(-7))
                    .CountAsync();

                return Ok(new
                {
                    TotalClients = totalClients,
                    ActiveWorkoutPlans = activeWorkoutPlans,
                    ActiveMealPlans = activeMealPlans,
                    RecentActivity = recentActivity
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques coach");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }
    }

    // DTOs pour CoachesController
    public class UpdateCoachProfileDto
    {
        public string? Specialization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string? Bio { get; set; }
        public decimal? HourlyRate { get; set; }
        public string? Certifications { get; set; }
        public bool? IsAvailable { get; set; }
    }

    public class CreateWorkoutPlanForClientDto
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Exercises { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public int DurationWeeks { get; set; } = 4;
        public string Difficulty { get; set; } = "Intermediate";
    }

    public class CreateMealPlanForClientDto
    {
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Monday { get; set; } = string.Empty;
        public string Tuesday { get; set; } = string.Empty;
        public string Wednesday { get; set; } = string.Empty;
        public string Thursday { get; set; } = string.Empty;
        public string Friday { get; set; } = string.Empty;
        public string Saturday { get; set; } = string.Empty;
        public string Sunday { get; set; } = string.Empty;
        public int CaloriesPerDay { get; set; }
        public string Macronutrients { get; set; } = string.Empty;
        public string? DietaryRestrictions { get; set; }
    }

    public class UpdateWorkoutPlanDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Exercises { get; set; }
        public string? Schedule { get; set; }
        public int? DurationWeeks { get; set; }
        public string? Difficulty { get; set; }
    }
}