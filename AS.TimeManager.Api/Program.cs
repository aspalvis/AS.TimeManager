using AS.TimeManager.Api.Data;
using AS.TimeManager.Api.Models;
using AS.TimeManager.Api.Services;
using AS.TimeManager.Api.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Razor Pages
builder.Services.AddRazorPages();

// Add Entity Framework
builder.Services.AddDbContext<TimeManagerDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=timemanager.db"
    )
);

builder.Services.AddScoped<IProfileService, ProfileService>();

// Add Identity
builder
    .Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Password settings
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 1;

        // Lockout settings
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.AllowedForNewUsers = true;

        // User settings
        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<TimeManagerDbContext>()
    .AddDefaultTokenProviders();

// Configure Identity for both API and Web
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
});

// Add JWT Authentication for API
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "YourVeryLongSecretKeyThatIsAtLeast32CharactersLong!";
var issuer = jwtSettings["Issuer"] ?? "AS.TimeManager.Api";
var audience = jwtSettings["Audience"] ?? "AS.TimeManager.Api";

builder
    .Services.AddAuthentication()
    .AddJwtBearer(
        JwtBearerDefaults.AuthenticationScheme,
        options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero,
            };
        }
    );

builder.Services.AddAuthorization(options =>
{
    // API policy for JWT
    options.AddPolicy(
        "ApiPolicy",
        policy =>
        {
            policy.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
            policy.RequireAuthenticatedUser();
        }
    );

    // Web policy for cookies
    options.AddPolicy(
        "WebPolicy",
        policy =>
        {
            policy.AuthenticationSchemes.Add(IdentityConstants.ApplicationScheme);
            policy.RequireAuthenticatedUser();
        }
    );
});

// Add services
builder.Services.AddScoped<ITimeEntryService, TimeEntryService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ILocalizationService, LocalizationService>();

// Add HTTP Client for calling our own API from Razor Pages
builder.Services.AddHttpClient(
    "TimeManagerApi",
    client =>
    {
        client.BaseAddress = new Uri("https://localhost:7149/api/");
    }
);

// Add CORS for API
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
        }
    );
});

// Add Swagger for API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        "v1",
        new()
        {
            Title = "AS Time Manager API",
            Version = "v1",
            Description =
                "A comprehensive time tracking API for managing work time, projects, and productivity with user authentication.",
        }
    );

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description =
                "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                new string[] { }
            },
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AS Time Manager API v1");
        c.RoutePrefix = "api-docs"; // Move Swagger to /api-docs
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Add user localization middleware after authentication
app.UseMiddleware<UserLocalizationMiddleware>();

// Map API controllers with API policy
app.MapControllers().RequireAuthorization("ApiPolicy");

// Map Razor Pages with Web policy
app.MapRazorPages();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// Default route to dashboard
app.MapGet(
    "/",
    context =>
    {
        context.Response.Redirect("/Dashboard");
        return Task.CompletedTask;
    }
);

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<TimeManagerDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        // Apply any pending migrations and create database if it doesn't exist
        await context.Database.MigrateAsync();

        // Update existing users with default localization settings if they don't have them
        var usersWithoutLocalization = await userManager.Users
            .Where(u => string.IsNullOrEmpty(u.Locale) || string.IsNullOrEmpty(u.Currency) || string.IsNullOrEmpty(u.TimeZone))
            .ToListAsync();

        foreach (var user in usersWithoutLocalization)
        {
            if (string.IsNullOrEmpty(user.Locale))
                user.Locale = "en-US";
            if (string.IsNullOrEmpty(user.Currency))
                user.Currency = "USD";
            if (string.IsNullOrEmpty(user.TimeZone))
                user.TimeZone = "UTC";
            if (string.IsNullOrEmpty(user.DateFormat))
                user.DateFormat = "MM/dd/yyyy";
            if (string.IsNullOrEmpty(user.TimeFormat))
                user.TimeFormat = "HH:mm";

            user.UpdatedAt = DateTime.UtcNow;
            await userManager.UpdateAsync(user);
        }

        if (usersWithoutLocalization.Any())
        {
            logger.LogInformation("Updated {Count} users with default localization settings", usersWithoutLocalization.Count);
        }

        logger.LogInformation("Database initialized successfully");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database");
        throw;
    }
}

app.Run();
