using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Epistemic.Models.Auth;
using Epistemic.Data;

namespace Epistemic.Services;

// ─── DTOs ────────────────────────────────────────────────────────────────────

public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string ExperienceLevel,
    string SelectedLanguages  // comma-separated: "java,python,dsa"
);

public record LoginRequest(
    string Email,
    string Password,
    bool   RememberMe = false
);

public record AuthResult(
    bool   Success,
    string? Error = null,
    ApplicationUser? User = null
);

// ─── Auth Service ─────────────────────────────────────────────────────────────

public class AuthService
{
    private readonly UserManager<ApplicationUser>  _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AuthService>           _logger;

    public AuthService(
        UserManager<ApplicationUser>   userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AuthService>           logger)
    {
        _userManager   = userManager;
        _signInManager = signInManager;
        _logger        = logger;
    }

    // ── REGISTER ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a new user in Azure SQL via ASP.NET Core Identity.
    /// Passwords are automatically hashed with PBKDF2 + salt by Identity.
    /// </summary>
    public async Task<AuthResult> RegisterAsync(RegisterRequest req)
    {
        // Check if email already exists
        var existing = await _userManager.FindByEmailAsync(req.Email);
        if (existing != null)
            return new AuthResult(false, "An account with this email already exists.");

        var user = new ApplicationUser
        {
            FirstName         = req.FirstName.Trim(),
            LastName          = req.LastName.Trim(),
            UserName          = req.Email.Trim().ToLower(),
            Email             = req.Email.Trim().ToLower(),
            ExperienceLevel   = req.ExperienceLevel,
            SelectedLanguages = req.SelectedLanguages,
            AuthProvider      = "local",
            CreatedAt         = DateTime.UtcNow,
            EmailConfirmed    = true, // skip email confirmation in demo
        };

        // Identity handles PBKDF2 password hashing automatically
        var result = await _userManager.CreateAsync(user, req.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            _logger.LogWarning("Registration failed for {Email}: {Errors}", req.Email, errors);
            return new AuthResult(false, errors);
        }

        _logger.LogInformation("New user registered: {Email}", req.Email);

        // Sign in immediately after registration
        await _signInManager.SignInAsync(user, isPersistent: false);
        return new AuthResult(true, User: user);
    }

    // ── LOGIN ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Authenticates user credentials against Azure SQL database.
    /// </summary>
    public async Task<AuthResult> LoginAsync(LoginRequest req)
    {
        var user = await _userManager.FindByEmailAsync(req.Email.Trim().ToLower());
        if (user == null)
            return new AuthResult(false, "No account found with this email address.");

        var result = await _signInManager.PasswordSignInAsync(
            user,
            req.Password,
            isPersistent:   req.RememberMe,
            lockoutOnFailure: true // locks after 5 failed attempts
        );

        if (result.Succeeded)
        {
            // Update last login timestamp
            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            _logger.LogInformation("User logged in: {Email}", req.Email);
            return new AuthResult(true, User: user);
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("Account locked: {Email}", req.Email);
            return new AuthResult(false, "Account is locked after too many failed attempts. Try again in 5 minutes.");
        }

        return new AuthResult(false, "Incorrect password. Please try again.");
    }

    // ── LOGOUT ────────────────────────────────────────────────────────────────

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }

    // ── GOOGLE OAUTH ──────────────────────────────────────────────────────────

    /// <summary>
    /// Creates or retrieves a user from Google OAuth claims.
    /// Called after Google redirects back to /signin-google.
    /// </summary>
    public async Task<AuthResult> HandleGoogleCallbackAsync(
        System.Security.Claims.ClaimsPrincipal principal)
    {
        var email     = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var firstName = principal.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value ?? "";
        var lastName  = principal.FindFirst(System.Security.Claims.ClaimTypes.Surname)?.Value ?? "";
        var avatar    = principal.FindFirst("picture")?.Value;
        var googleId  = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(email))
            return new AuthResult(false, "Could not retrieve email from Google.");

        // Find existing or create new user
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                FirstName      = firstName,
                LastName       = lastName,
                UserName       = email.ToLower(),
                Email          = email.ToLower(),
                EmailConfirmed = true,
                AuthProvider   = "google",
                AvatarUrl      = avatar,
                CreatedAt      = DateTime.UtcNow,
            };

            var createResult = await _userManager.CreateAsync(user);
            if (!createResult.Succeeded)
                return new AuthResult(false, "Failed to create account from Google login.");

            // Link Google login to user
            await _userManager.AddLoginAsync(user,
                new UserLoginInfo("Google", googleId ?? email, "Google"));
        }
        else
        {
            // Update avatar if changed
            user.AvatarUrl = avatar;
            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return new AuthResult(true, User: user);
    }

    // ── GET CURRENT USER ──────────────────────────────────────────────────────

    public async Task<ApplicationUser?> GetUserByEmailAsync(string email) =>
        await _userManager.FindByEmailAsync(email);

    public async Task<ApplicationUser?> GetUserByIdAsync(string id) =>
        await _userManager.FindByIdAsync(id);
}

// ─── User Progress Service (DB-backed) ───────────────────────────────────────

public class DbProgressService
{
    private readonly AppDbContext _db;

    public DbProgressService(AppDbContext db) => _db = db;

    public async Task<bool> IsCompleteAsync(string userId, string categoryId, string topicId) =>
        await _db.UserProgresses.AnyAsync(p =>
            p.UserId == userId && p.CategoryId == categoryId &&
            p.TopicId == topicId && p.Completed);

    public async Task MarkCompleteAsync(string userId, string categoryId, string topicId)
    {
        var existing = await _db.UserProgresses.FirstOrDefaultAsync(p =>
            p.UserId == userId && p.CategoryId == categoryId && p.TopicId == topicId);

        if (existing == null)
        {
            _db.UserProgresses.Add(new UserProgress
            {
                UserId = userId, CategoryId = categoryId,
                TopicId = topicId, Completed = true, Points = 10
            });
        }
        else
        {
            existing.Completed = true;
            existing.Points = 10;
        }

        // Add 10 points to user
        var user = await _db.Users.FindAsync(userId);
        if (user != null) { user.TotalPoints += 10; }

        await _db.SaveChangesAsync();
    }

    public async Task<int> GetCategoryProgressAsync(string userId, string categoryId, int total)
    {
        if (total == 0) return 0;
        var done = await _db.UserProgresses
            .CountAsync(p => p.UserId == userId && p.CategoryId == categoryId && p.Completed);
        return (int)((double)done / total * 100);
    }

    public async Task RecordQuizAsync(string userId, string categoryId, int correct, int total)
    {
        _db.QuizAttempts.Add(new QuizAttempt
        {
            UserId = userId, CategoryId = categoryId,
            TotalQuestions = total, CorrectAnswers = correct
        });
        var user = await _db.Users.FindAsync(userId);
        if (user != null)
        {
            user.TotalPoints += correct * 5;
            user.QuizzesTaken++;
        }
        await _db.SaveChangesAsync();
    }
}
