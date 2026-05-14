using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Epistemic.Models.Auth;

namespace Epistemic.Data;

/// <summary>
/// EF Core DbContext for Epistemic — connects to Azure SQL Database.
/// Inherits from IdentityDbContext to include all ASP.NET Core Identity tables.
/// </summary>
public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    // ── Custom tables ──────────────────────────────────────
    public DbSet<UserProgress> UserProgresses { get; set; } = null!;
    public DbSet<QuizAttempt>  QuizAttempts   { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // required for Identity tables

        // ── ApplicationUser ────────────────────────────────
        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FirstName).HasMaxLength(100);
            e.Property(u => u.LastName).HasMaxLength(100);
            e.Property(u => u.SelectedLanguages).HasMaxLength(200);
            e.Property(u => u.ExperienceLevel).HasMaxLength(20).HasDefaultValue("beginner");
            e.Property(u => u.AuthProvider).HasMaxLength(20).HasDefaultValue("local");
            e.Property(u => u.AvatarUrl).HasMaxLength(500);
            e.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // ── UserProgress ───────────────────────────────────
        builder.Entity<UserProgress>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.CategoryId).HasMaxLength(50).IsRequired();
            e.Property(p => p.TopicId).HasMaxLength(100).IsRequired();
            e.Property(p => p.CompletedAt).HasDefaultValueSql("GETUTCDATE()");

            // One user → many progress records
            e.HasOne(p => p.User)
             .WithMany(u => u.Progresses)
             .HasForeignKey(p => p.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            // Unique index: one record per user per topic
            e.HasIndex(p => new { p.UserId, p.CategoryId, p.TopicId }).IsUnique();
        });

        // ── QuizAttempt ────────────────────────────────────
        builder.Entity<QuizAttempt>(e =>
        {
            e.HasKey(q => q.Id);
            e.Property(q => q.CategoryId).HasMaxLength(50);
            e.Property(q => q.TakenAt).HasDefaultValueSql("GETUTCDATE()");

            e.HasOne(q => q.User)
             .WithMany()
             .HasForeignKey(q => q.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Rename Identity tables (optional but cleaner) ──
        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("Roles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("UserTokens");
    }
}
