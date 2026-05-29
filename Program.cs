using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SecureCloudEats.Api.Data;
using SecureCloudEats.Api.Services;
using SecureCloudEats.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// Database
// ===============================
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["SQLAZURECONNSTR_DefaultConnection"];

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is missing. Configure ConnectionStrings:DefaultConnection (or SQLAZURECONNSTR_DefaultConnection in Azure App Service).");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

// ===============================
// Controllers
// ===============================
builder.Services.AddControllers();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddHttpClient<IRazorpayService, RazorpayService>();

// ===============================
// CORS for Angular frontend
// ===============================
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        var allowedOriginsFromArray = builder.Configuration
            .GetSection("AllowedOrigins")
            .Get<string[]>();

        var allowedOriginsFromString = builder.Configuration["AllowedOrigins"];
        var parsedOrigins = (allowedOriginsFromString ?? string.Empty)
            .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var allowedOrigins = (allowedOriginsFromArray ?? Array.Empty<string>())
            .Concat(parsedOrigins)
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
            return;
        }

        policy.WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "https://orange-sand-0f422aa00.7.azurestaticapps.net",
                "https://lively-water-0741b2500.7.azurestaticapps.net"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ===============================
// JWT Authentication
// ===============================
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) || string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new Exception("JWT config missing. Add Jwt:Key, Jwt:Issuer, and Jwt:Audience in appsettings or Azure App Settings.");
}

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,

        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("AuthPolicy", _ =>
        RateLimitPartition.GetFixedWindowLimiter("AuthPolicy", _ => new FixedWindowRateLimiterOptions
    {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        }));
});

// ===============================
// Swagger
// ===============================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
var swaggerEnabled = builder.Configuration.GetValue<bool>("Swagger:Enabled");

// ===============================
// Auto Migration + Database Seeding
// ===============================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var runMigrationsOnStartup = builder.Configuration.GetValue<bool>("Database:RunMigrationsOnStartup");
    var runSeedOnStartup = builder.Configuration.GetValue<bool>("Database:RunSeedOnStartup");

    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        if (runMigrationsOnStartup)
        {
            await context.Database.MigrateAsync();
        }

        if (runSeedOnStartup)
        {
            await DbSeeder.SeedAsync(context, builder.Configuration);
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database migration/seeding failed: {ex.Message}");
        // Keep app booting in Azure; endpoint-level issues can be diagnosed without total startup failure.
    }
}

// ===============================
// Middleware Pipeline
// ===============================

if (app.Environment.IsDevelopment() || swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHsts();

app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
