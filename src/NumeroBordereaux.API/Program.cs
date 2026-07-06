using System.Text;
using dotenv.net;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NumeroBordereaux.Application.Interfaces;
using NumeroBordereaux.Infrastructure;
using NumeroBordereaux.Infrastructure.Services;
using NumeroBordereaux.Persistence;

DotEnv.Load();

var builder = WebApplication.CreateBuilder(args);

// Add environment variables
builder.Configuration.AddEnvironmentVariables();

// Validate configuration
var connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("CONNECTION_STRING environment variable not set.");

// Get JWT settings from configuration (JwtSettings section)
var jwtSettingsSection = builder.Configuration.GetSection("JwtSettings");
var jwtSecretKey = jwtSettingsSection["SecretKey"];
if (string.IsNullOrWhiteSpace(jwtSecretKey) || jwtSecretKey.Length < 32)
    throw new InvalidOperationException("JwtSettings:SecretKey configuration not set or too short (min 32 chars).");

var jwtIssuer = jwtSettingsSection["Issuer"] ?? "NumeroBordereaux";
var jwtAudience = jwtSettingsSection["Audience"] ?? "NumeroBordereauxUsers";

var bnetdApiBaseUrl = Environment.GetEnvironmentVariable("BNETD_API_BASE_URL");
if (string.IsNullOrWhiteSpace(bnetdApiBaseUrl))
    throw new InvalidOperationException("BNETD_API_BASE_URL environment variable not set.");

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add JWT Authentication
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
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Configuration CORS : autorise le frontend Angular en développement
// AllowCredentials() est requis pour le cookie HttpOnly refreshToken
builder.Services.AddCors(options =>
{
    options.AddPolicy("PolitiqueFrontend", politique =>
        politique
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

// Add layers
// builder.Services.AddApplication();
builder.Services.AddInfrastructure();
builder.Services.AddPersistence(connectionString);

// Add BNETD AD API HttpClient
builder.Services.AddHttpClient<IBnetdAdApiService, BnetdAdApiService>(client =>
{
    client.BaseAddress = new Uri(bnetdApiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting(); // Doit précéder UseCors pour que les préflights OPTIONS soient interceptés
app.UseCors("PolitiqueFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
