using System.Text;
using CampusAI.Auth.Configuration;
using CampusAI.Auth.Domain;
using CampusAI.Auth.Infrastructure;
using CampusAI.Auth.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var apiContentRoot = Path.Combine(Directory.GetCurrentDirectory(), "src", "CampusAI.Auth");
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.Exists(apiContentRoot) ? apiContentRoot : AppContext.BaseDirectory
});
var connectionString = builder.Configuration.GetConnectionString("CampusAIAuthConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configure the ConnectionStrings:CampusAIAuthConnection setting.");
}

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Configure the Jwt settings.");
if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) || string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
    Encoding.UTF8.GetByteCount(jwtOptions.SigningKey) < 32 || jwtOptions.ExpiryMinutes is < 1 or > 1440)
{
    throw new InvalidOperationException("Jwt issuer and audience are required, signing key must be at least 32 bytes, and expiry must be 1-1440 minutes.");
}

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<ActiveDirectoryOptions>(builder.Configuration.GetSection("ActiveDirectory"));
builder.Services.AddDbContext<CampusIdentityDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IPasswordHasher<StudentLogin>, PasswordHasher<StudentLogin>>();
builder.Services.AddScoped<ICampusAuthenticationService, CampusAuthenticationService>();
builder.Services.AddScoped<IAuthTokenService, JwtTokenService>();
builder.Services.AddScoped<IActiveDirectoryAuthenticator, ActiveDirectoryAuthenticator>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = System.Security.Claims.ClaimTypes.Name,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
    options.AddPolicy("StudentsOnly", policy => policy.RequireRole("student"));
    options.AddPolicy("ExternalOnly", policy => policy.RequireRole("external"));
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "CampusAI Auth API",
        Version = "v1"
    });
});

var app = builder.Build();
var seedSampleData = app.Configuration.GetValue<bool>("Database:SeedSampleData");
if (seedSampleData && !app.Environment.IsDevelopment())
{
    throw new InvalidOperationException("Database:SeedSampleData can only be enabled in the Development environment.");
}

if (app.Configuration.GetValue<bool>("Database:EnsureCreated") || seedSampleData)
{
    await using var scope = app.Services.CreateAsyncScope();
    var database = scope.ServiceProvider.GetRequiredService<CampusIdentityDbContext>();

    if (app.Configuration.GetValue<bool>("Database:EnsureCreated"))
    {
        await database.Database.EnsureCreatedAsync();
    }

    if (seedSampleData)
    {
        await CampusIdentitySampleDataSeeder.SeedAsync(database, app.Logger);
    }
}

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CampusAI Auth API v1");
    options.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.Run();

public partial class Program;
