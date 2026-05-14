using Epistemic.Data;
using Epistemic.Models.Auth;
using Epistemic.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── Read config ────────────────────────────────────────────────
var connStr      = builder.Configuration.GetConnectionString("AzureSQL") ?? "";
var googleId     = builder.Configuration["Authentication:Google:ClientId"]     ?? "";
var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
bool hasAzureSQL = !string.IsNullOrEmpty(connStr) && !connStr.Contains("YOUR_SERVER");
bool hasGoogle   = !string.IsNullOrEmpty(googleId) && !googleId.Contains("YOUR_GOOGLE");

// ── STEP 1: EF Core + Azure SQL ────────────────────────────────
if (hasAzureSQL)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connStr,
            sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null)));
}
else
{
    // Fallback: in-memory SQLite so app runs without Azure SQL configured
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("EpistemicLocal"));
    Console.WriteLine("⚠  Azure SQL not configured — using in-memory DB (data resets on restart).");
    Console.WriteLine("   See AZURE_SETUP_GUIDE.md to connect Azure SQL Database.");
}

// ── STEP 2: ASP.NET Core Identity ─────────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength         = 8;
    options.Password.RequireDigit           = false;
    options.Password.RequireUppercase       = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan  = TimeSpan.FromMinutes(5);
    options.User.RequireUniqueEmail         = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ── STEP 3: Authentication (Cookie + Google OAuth) ─────────────
var authBuilder = builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme          = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath         = "/login";
    options.LogoutPath        = "/logout";
    options.ExpireTimeSpan    = TimeSpan.FromDays(30);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly   = true;
    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
});

// Only add Google if credentials are configured
if (hasGoogle)
{
    authBuilder.AddGoogle(options =>
    {
        options.ClientId     = googleId;
        options.ClientSecret = googleSecret;
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.ClaimActions.MapJsonKey("picture", "picture");
        options.CallbackPath = "/signin-google";
    });
    Console.WriteLine("✅ Google OAuth configured.");
}
else
{
    Console.WriteLine("⚠  Google OAuth not configured — see AZURE_SETUP_GUIDE.md Part 3.");
}

// ── STEP 4: Blazor + Authorization ────────────────────────────
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// ── STEP 5: Application Services ──────────────────────────────
builder.Services.AddSingleton<TutorialService>();
builder.Services.AddSingleton<QuizService>();
builder.Services.AddSingleton<SearchService>();
builder.Services.AddScoped<ProgressService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DbProgressService>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ── STEP 6: Auto-migrate database ─────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        if (hasAzureSQL)
        {
            await db.Database.MigrateAsync();
            Console.WriteLine("✅ Azure SQL Database migrated successfully.");
        }
        else
        {
            await db.Database.EnsureCreatedAsync(); // create in-memory schema
            Console.WriteLine("✅ In-memory database ready.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠  Database setup error: {ex.Message}");
    }
}

// ── STEP 7: Middleware Pipeline ────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

// Logout endpoint
app.MapGet("/logout", async (SignInManager<ApplicationUser> signIn) =>
{
    await signIn.SignOutAsync();
    return Results.Redirect("/");
});

// Google OAuth challenge (only if Google is configured)
if (hasGoogle)
{
    app.MapGet("/challenge/Google", async (HttpContext ctx, string? returnUrl) =>
    {
        var props = new Microsoft.AspNetCore.Authentication.AuthenticationProperties
        {
            RedirectUri = returnUrl ?? "/"
        };
        await ctx.ChallengeAsync("Google", props);
    });
}
else
{
    // Friendly message when Google not configured
    app.MapGet("/challenge/Google", () =>
        Results.Redirect("/login?error=GoogleNotConfigured"));
}

app.MapRazorComponents<Epistemic.Components.App>().AddInteractiveServerRenderMode();
app.Run();
