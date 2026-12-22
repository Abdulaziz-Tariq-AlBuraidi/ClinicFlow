using Scalar.AspNetCore;
using ClinicFlow.Services;
using ClinicFlow.Helpers;
using ClinicFlow.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Register Services
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Register Configuration
builder.Services.Configure<AppointmentRuleOptions>(
    builder.Configuration.GetSection(
        AppointmentRuleOptions.SectionName
    )
);

// JWT Configuration
var jwtConfig = builder.Configuration
    .GetSection(JwtOptions.SectionName);

builder.Services.Configure<JwtOptions>(jwtConfig);

// Database Connection
var connStr = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ClinicFlowContext>(
    options => options.UseSqlite(connStr)
);

// Identity
builder.Services
    .AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<ClinicFlowContext>();

// JWT Authentication
var jwt = jwtConfig.Get<JwtOptions>()!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(options =>
{
    options.MapInboundClaims = true;

    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SigningKey)),

            ValidateLifetime = true,
            ValidateIssuer = false,
            ValidateAudience = false,
        };
});

// DI Container
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddSingleton<ProfilePhotoStorage>();

var app = builder.Build();

// Configure HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    app.MapGet("/", () => Results.Redirect("/scalar/v1"))
        .ExcludeFromDescription();

    // Seed Admin User
    await AdminSeeder.SeedAdminUserAsync(app);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();