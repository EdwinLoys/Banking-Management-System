using BankingAPI.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using BankingAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankingAPI;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString) ||
            connectionString.Contains("YOUR_CONNECTION_STRING_HERE", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is missing. Configure it with user secrets or ConnectionStrings__DefaultConnection.");
        }

        var jwtKey = builder.Configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(jwtKey) ||
            jwtKey.Contains("YOUR_JWT_KEY_HERE", StringComparison.OrdinalIgnoreCase) ||
            Encoding.UTF8.GetByteCount(jwtKey) < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key must be configured with a secret of at least 32 bytes. Use user secrets or Jwt__Key.");
        }

        var bootstrapAdminEmail = builder.Configuration["BootstrapAdmin:Email"]?.Trim();
        var bootstrapAdminPassword = builder.Configuration["BootstrapAdmin:Password"];
        var bootstrapAdminFullName = builder.Configuration["BootstrapAdmin:FullName"]?.Trim();
        var hasBootstrapAdminEmail = !string.IsNullOrWhiteSpace(bootstrapAdminEmail);
        var hasBootstrapAdminPassword = !string.IsNullOrWhiteSpace(bootstrapAdminPassword);

        if (hasBootstrapAdminEmail != hasBootstrapAdminPassword)
        {
            throw new InvalidOperationException(
                "Configure both BootstrapAdmin:Email and BootstrapAdmin:Password, or leave both unset.");
        }

        if (hasBootstrapAdminEmail &&
            (!new EmailAddressAttribute().IsValid(bootstrapAdminEmail) ||
             Encoding.UTF8.GetByteCount(bootstrapAdminPassword!) is < 12 or > 72))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Email must be valid and BootstrapAdmin:Password must be 12-72 UTF-8 bytes.");
        }

        builder.Services.AddScoped<BankingAPI.Services.AuditService>();
        builder.Services.AddDbContext<BankingContext>(options =>
            options.UseSqlServer(connectionString));

        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? Array.Empty<string>();

        if (allowedOrigins.Length == 0 && builder.Environment.IsDevelopment())
            allowedOrigins = new[] { "http://localhost:3000" };

        builder.Services.AddCors(options =>
            options.AddPolicy("AllowReact", policy =>
            {
                if (allowedOrigins.Length > 0)
                    policy.WithOrigins(allowedOrigins);

                policy.AllowAnyHeader().AllowAnyMethod();
            }));

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddHealthChecks();

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Bank System API", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your token like this: Bearer eyJhbGci..."
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        var app = builder.Build();

        if (hasBootstrapAdminEmail)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BankingContext>();

            if (!await db.Users.AnyAsync())
            {
                db.Users.Add(new User
                {
                    FullName = string.IsNullOrWhiteSpace(bootstrapAdminFullName)
                        ? "Administrator"
                        : bootstrapAdminFullName,
                    Email = bootstrapAdminEmail!.ToLowerInvariant(),
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(bootstrapAdminPassword),
                    Role = "Admin"
                });
                await db.SaveChangesAsync();
            }
        }

        if (app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("Swagger:Enabled"))
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRouting();
        app.UseCors("AllowReact");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHealthChecks("/health"); // Liveness: confirms the API process is running.
        app.MapGet("/health/ready", async (BankingContext db, CancellationToken cancellationToken) =>
        {
            try
            {
                var canConnect = await db.Database.CanConnectAsync(cancellationToken);
                return canConnect
                    ? Results.Ok(new { status = "Healthy", database = "Connected" })
                    : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
            catch
            {
                return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
            }
        }); // Readiness: confirms SQL Server is reachable.
        app.MapControllers();

        // Hosting platforms terminate HTTPS at their reverse proxy.
        await app.RunAsync();
    }
}
