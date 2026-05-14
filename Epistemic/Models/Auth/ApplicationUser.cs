using Microsoft.AspNetCore.Identity;

namespace Epistemic.Models.Auth;

/// <summary>
/// Extended ASP.NET Core Identity user — stored in Azure SQL via EF Core.
/// Inherits built-in columns: Id, UserName, Email, PasswordHash, etc.
/// </summary>
public class ApplicationUser : IdentityUser
{
    // ── Profile ────────────────────────────────────────────
    public string FirstName { get; set; } = "";
    public string LastName  { get; set; } = "";

    public string FullName => $"{FirstName} {LastName}".Trim();

    // ── Learning preferences ───────────────────────────────
    /// <summary>Comma-separated language IDs: "java,python,csharp"</summary>
    public string SelectedLanguages { get; set; } = "";

    /// <summary>beginner | intermediate | advanced</summary>
    public string ExperienceLevel { get; set; } = "beginner";

    // ── Gamification ───────────────────────────────────────
    public int TotalPoints  { get; set; } = 0;
    public int LoginStreak  { get; set; } = 0;
    public int QuizzesTaken { get; set; } = 0;

    // ── Timestamps ─────────────────────────────────────────
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    // ── OAuth ──────────────────────────────────────────────
    /// <summary>google | github | local</summary>
    public string AuthProvider { get; set; } = "local";
    public string? AvatarUrl   { get; set; }

    // ── Navigation ─────────────────────────────────────────
    public ICollection<UserProgress> Progresses { get; set; } = new List<UserProgress>();
}

/// <summary>
/// Tracks which tutorial topics a user has completed.
/// </summary>
public class UserProgress
{
    public int    Id         { get; set; }
    public string UserId     { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string TopicId    { get; set; } = "";
    public bool   Completed  { get; set; } = false;
    public int    Points     { get; set; } = 0;
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ApplicationUser User { get; set; } = null!;
}

/// <summary>
/// Records quiz attempts and scores.
/// </summary>
public class QuizAttempt
{
    public int    Id             { get; set; }
    public string UserId         { get; set; } = "";
    public string CategoryId     { get; set; } = "";
    public int    TotalQuestions { get; set; }
    public int    CorrectAnswers { get; set; }
    public double Percentage     => TotalQuestions > 0 ? (double)CorrectAnswers / TotalQuestions * 100 : 0;
    public DateTime TakenAt     { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
}
