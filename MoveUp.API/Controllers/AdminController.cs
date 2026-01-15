using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoveUp.API.Data;
using MoveUp.API.Models;

namespace MoveUp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/admin/pending-coaches
        [HttpGet("pending-coaches")]
        public async Task<IActionResult> GetPendingCoaches()
        {
            try
            {
                var pendingCoaches = await _context.CoachProfiles
                    .Include(c => c.User)
                    .Where(c => !c.User.IsApproved)
                    .Select(c => new
                    {
                        c.Id,
                        UserId = c.User.Id,
                        Name = $"{c.User.FirstName} {c.User.LastName}",
                        c.User.Email,
                        c.User.PhoneNumber,
                        c.Specialization,
                        c.YearsOfExperience,
                        c.Certifications,
                        RegistrationDate = c.User.CreatedAt
                    })
                    .ToListAsync();

                return Ok(pendingCoaches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des coachs en attente");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // PUT: api/admin/approve-coach/{id}
        [HttpPut("approve-coach/{id}")]
        public async Task<IActionResult> ApproveCoach(int id)
        {
            try
            {
                var coach = await _context.CoachProfiles
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (coach == null)
                    return NotFound(new { message = "Coach non trouvé" });

                coach.User.IsApproved = true;
                coach.User.UpdatedAt = DateTime.UtcNow;
                coach.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = $"Coach {coach.User.FirstName} {coach.User.LastName} approuvé avec succès" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'approbation du coach {CoachId}", id);
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // PUT: api/admin/reject-coach/{id}
        [HttpPut("reject-coach/{id}")]
        public async Task<IActionResult> RejectCoach(int id)
        {
            try
            {
                var coach = await _context.CoachProfiles
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (coach == null)
                    return NotFound(new { message = "Coach non trouvé" });

                // Supprimer le profil coach
                _context.CoachProfiles.Remove(coach);
                await _context.SaveChangesAsync();

                return Ok(new { 
                    message = $"Coach {coach.User.FirstName} {coach.User.LastName} rejeté et supprimé" 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du rejet du coach {CoachId}", id);
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/admin/users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Subscription)
                    .Include(u => u.CoachProfile)
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.Role,
                        u.IsApproved,
                        u.CreatedAt,
                        Subscription = u.Subscription != null ? new
                        {
                            u.Subscription.PlanName,
                            u.Subscription.IsActive,
                            u.Subscription.EndDate
                        } : null,
                        IsCoach = u.CoachProfile != null,
                        CoachInfo = u.CoachProfile != null ? new
                        {
                            u.CoachProfile.Specialization,
                            u.CoachProfile.YearsOfExperience
                        } : null
                    })
                    .OrderByDescending(u => u.CreatedAt)
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des utilisateurs");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/admin/statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var totalUsers = await _context.Users.CountAsync();
                var totalCoaches = await _context.CoachProfiles.CountAsync();
                var activeSubscriptions = await _context.Subscriptions
                    .CountAsync(s => s.IsActive && s.EndDate > DateTime.UtcNow);
                
                var pendingCoaches = await _context.Users
                    .CountAsync(u => u.Role == "Coach" && !u.IsApproved);

                var recentWorkoutPlans = await _context.WorkoutPlans
                    .CountAsync(wp => wp.CreatedAt >= DateTime.UtcNow.AddDays(-7));

                var recentMealPlans = await _context.MealPlans
                    .CountAsync(mp => mp.CreatedAt >= DateTime.UtcNow.AddDays(-7));

                return Ok(new
                {
                    TotalUsers = totalUsers,
                    TotalCoaches = totalCoaches,
                    ActiveSubscriptions = activeSubscriptions,
                    PendingCoaches = pendingCoaches,
                    RecentWorkoutPlans = recentWorkoutPlans,
                    RecentMealPlans = recentMealPlans,
                    GeneratedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }
    }
}