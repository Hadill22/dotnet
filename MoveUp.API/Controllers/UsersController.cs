// Controllers/UsersController.cs (À CRÉER)
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoveUp.API.Data;
using MoveUp.API.Models;

namespace MoveUp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User,Coach,Admin")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ApplicationDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/users/available-coaches
        [HttpGet("available-coaches")]
        public async Task<IActionResult> GetAvailableCoaches()
        {
            try
            {
                var coaches = await _context.CoachProfiles
                    .Include(c => c.User)
                    .Where(c => c.IsAvailable && c.User.IsApproved)
                    .Select(c => new
                    {
                        CoachId = c.User.Id,
                        Name = $"{c.User.FirstName} {c.User.LastName}",
                        c.User.Email,
                        c.Specialization,
                        c.YearsOfExperience,
                        c.Bio,
                        c.HourlyRate,
                        TotalClients = _context.Users.Count(u => u.CoachId == c.UserId)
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

        // PUT: api/users/choose-coach/{coachId}
        [HttpPut("choose-coach/{coachId}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> ChooseCoach(int coachId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                // Vérifier que le coach existe et est disponible
                var coach = await _context.Users
                    .Include(u => u.CoachProfile)
                    .FirstOrDefaultAsync(u => u.Id == coachId && 
                                            u.Role == "Coach" && 
                                            u.IsApproved && 
                                            u.CoachProfile.IsAvailable);

                if (coach == null)
                    return NotFound(new { message = "Coach non trouvé ou non disponible" });

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé" });

                user.CoachId = coachId;
                user.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = $"Coach {coach.FirstName} {coach.LastName} assigné avec succès" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du choix du coach");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/users/my-workout-plans
        [HttpGet("my-workout-plans")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyWorkoutPlans()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plans = await _context.WorkoutPlans
                    .Where(wp => wp.UserId == userId)
                    .Include(wp => wp.Coach)
                    .OrderByDescending(wp => wp.CreatedAt)
                    .Select(wp => new
                    {
                        wp.Id,
                        wp.Title,
                        wp.Description,
                        wp.Exercises,
                        wp.Schedule,
                        wp.DurationWeeks,
                        wp.Difficulty,
                        wp.CreatedAt,
                        CoachName = $"{wp.Coach.FirstName} {wp.Coach.LastName}"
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

        // GET: api/users/my-meal-plans
        [HttpGet("my-meal-plans")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMyMealPlans()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var plans = await _context.MealPlans
                    .Where(mp => mp.UserId == userId)
                    .Include(mp => mp.Coach)
                    .OrderByDescending(mp => mp.CreatedAt)
                    .Select(mp => new
                    {
                        mp.Id,
                        mp.Title,
                        mp.Description,
                        mp.CaloriesPerDay,
                        mp.DietaryRestrictions,
                        mp.CreatedAt,
                        CoachName = $"{mp.Coach.FirstName} {mp.Coach.LastName}"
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

        // GET: api/users/my-subscription
        [HttpGet("my-subscription")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetMySubscription()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var subscription = await _context.Subscriptions
                    .Where(s => s.UserId == userId)
                    .Select(s => new
                    {
                        s.PlanName,
                        s.Price,
                        s.StartDate,
                        s.EndDate,
                        s.IsActive,
                        DaysLeft = (s.EndDate - DateTime.UtcNow).Days
                    })
                    .FirstOrDefaultAsync();

                if (subscription == null)
                    return NotFound(new { message = "Aucun abonnement trouvé" });

                return Ok(subscription);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'abonnement");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/users/profile
        [HttpGet("profile")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetUserProfile()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                
                var user = await _context.Users
                    .Include(u => u.Subscription)
                    .Include(u => u.Coach)
                    .Where(u => u.Id == userId)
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
                        Coach = u.Coach != null ? new
                        {
                            u.Coach.Id,
                            Name = $"{u.Coach.FirstName} {u.Coach.LastName}",
                            u.Coach.Email
                        } : null,
                        Subscription = u.Subscription != null ? new
                        {
                            u.Subscription.PlanName,
                            u.Subscription.IsActive,
                            u.Subscription.EndDate
                        } : null
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé" });

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du profil utilisateur");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }
    }
}