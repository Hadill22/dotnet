using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MoveUp.API.Data;
using MoveUp.API.Models;
using BCrypt.Net;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MoveUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, ILogger<AuthController> logger, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                    return BadRequest(new { message = "Email et mot de passe sont requis" });

                // Vérifier si l'email existe déjà
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (existingUser != null)
                    return Conflict(new { message = "Email déjà utilisé" });

                // Vérifier le type de compte
                if (dto.AccountType != "User" && dto.AccountType != "Coach")
                    return BadRequest(new { message = "Type de compte invalide. Choisissez 'User' ou 'Coach'" });

                // Créer l'utilisateur
                var user = new User
                {
                    FirstName = dto.FirstName ?? "",
                    LastName = dto.LastName ?? "",
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = dto.AccountType,
                    IsApproved = dto.AccountType == "User", // Les coaches doivent être approuvés par un admin
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Créer un profil coach si nécessaire
                if (dto.AccountType == "Coach")
                {
                    var coachProfile = new CoachProfile
                    {
                        UserId = user.Id,
                        IsAvailable = false,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.CoachProfiles.Add(coachProfile);
                    await _context.SaveChangesAsync();
                }

                // Créer un abonnement par défaut pour les utilisateurs
                if (dto.AccountType == "User")
                {
                    var subscription = new Subscription
                    {
                        UserId = user.Id,
                        PlanName = "Free",
                        Price = 0,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddYears(1),
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Subscriptions.Add(subscription);
                    await _context.SaveChangesAsync();
                }

                // Générer un token JWT
                var token = GenerateJwtToken(user);

                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        id = user.Id,
                        email = user.Email,
                        role = user.Role,
                        firstName = user.FirstName,
                        lastName = user.LastName,
                        isApproved = user.IsApproved
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'inscription pour l'email: {Email}", dto.Email);
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest dto)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                    return BadRequest(new { message = "Email et mot de passe sont requis" });

                // Trouver l'utilisateur
                var user = await _context.Users
                    .Include(u => u.Subscription)
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (user == null)
                    return Unauthorized(new { message = "Email ou mot de passe incorrect" });

                // Vérifier le mot de passe
                if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Email ou mot de passe incorrect" });

                // Vérifier si le coach est approuvé
                if (user.Role == "Coach" && !user.IsApproved)
                    return Unauthorized(new { message = "Votre compte coach n'a pas encore été approuvé par l'administrateur" });

                // Générer un token JWT
                var token = GenerateJwtToken(user);

                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        id = user.Id,
                        email = user.Email,
                        role = user.Role,
                        firstName = user.FirstName,
                        lastName = user.LastName,
                        isApproved = user.IsApproved,
                        subscription = user.Subscription != null ? new
                        {
                            planName = user.Subscription.PlanName,
                            isActive = user.Subscription.IsActive,
                            endDate = user.Subscription.EndDate
                        } : null
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la connexion pour l'email: {Email}", dto.Email);
                return StatusCode(500, new
                {
                    message = "Internal server error",
                    error = ex.Message
                });
            }
        }

        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminRequest dto)
        {
            try
            {
                // Validation
                if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                    return BadRequest(new { message = "Email et mot de passe sont requis" });

                // Vérifier si l'email existe déjà
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == dto.Email);

                if (existingUser != null)
                    return Conflict(new { message = "Email déjà utilisé" });

                // Créer l'admin
                var admin = new User
                {
                    FirstName = dto.FirstName ?? "Admin",
                    LastName = dto.LastName ?? "System",
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = "Admin",
                    IsApproved = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Users.Add(admin);
                await _context.SaveChangesAsync();

                // Générer un token JWT
                var token = GenerateJwtToken(admin);

                return Ok(new
                {
                    token = token,
                    user = new
                    {
                        id = admin.Id,
                        email = admin.Email,
                        role = admin.Role,
                        firstName = admin.FirstName,
                        lastName = admin.LastName,
                        isApproved = admin.IsApproved
                    },
                    message = "Admin créé avec succès"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'admin");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

       private string GenerateJwtToken(User user)
{
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "super-secret-jwt-key-32-chars-minimum-here!!");
    
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim("userId", user.Id.ToString()), // AJOUTEZ CELLE-CI !
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.GivenName, user.FirstName),
            new Claim(ClaimTypes.Surname, user.LastName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("IsApproved", user.IsApproved.ToString())
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key), 
            SecurityAlgorithms.HmacSha256Signature)
    };
    
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
}

        [HttpGet("debug")]
        public async Task<IActionResult> Debug()
        {
            try
            {
                var userCount = await _context.Users.CountAsync();
                var subscriptionCount = await _context.Subscriptions.CountAsync();
                var coachCount = await _context.CoachProfiles.CountAsync();

                var allUsers = await _context.Users
                    .Select(u => new { u.Id, u.Email, u.FirstName, u.LastName, u.Role, u.IsApproved })
                    .ToListAsync();

                return Ok(new
                {
                    database = "MoveUpDB (PostgreSQL)",
                    userCount = userCount,
                    subscriptionCount = subscriptionCount,
                    coachProfileCount = coachCount,
                    allUsers = allUsers,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    error = ex.Message,
                    database = "Error connecting"
                });
            }
        }

        // GET: api/auth/check-email/{email}
        [HttpGet("check-email/{email}")]
        public async Task<IActionResult> CheckEmail(string email)
        {
            try
            {
                var exists = await _context.Users
                    .AnyAsync(u => u.Email == email);

                return Ok(new { emailExists = exists });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification de l'email: {Email}", email);
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }

        // GET: api/auth/profile (pour tester l'authentification)
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                // Simuler un utilisateur connecté (à remplacer par JWT)
                return Ok(new
                {
                    message = "Endpoint de test - à implémenter avec JWT",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du profil");
                return StatusCode(500, new { message = "Erreur interne du serveur" });
            }
        }
    }

    // DTO Classes
    public class LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }

    public class RegisterRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? AccountType { get; set; } // "User" ou "Coach"
    }

    public class CreateAdminRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}