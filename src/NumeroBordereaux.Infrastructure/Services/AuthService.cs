using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using NumeroBordereaux.Application.DTOs.Auth;
using NumeroBordereaux.Application.Interfaces;
using NumeroBordereaux.Domain.Entities;
using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUtilisateurRepository _utilisateurRepository;
    private readonly IBnetdAdApiService _bnetdAdApiService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUtilisateurRepository utilisateurRepository, IBnetdAdApiService bnetdAdApiService, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _utilisateurRepository = utilisateurRepository;
        _bnetdAdApiService = bnetdAdApiService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var adUser = await _bnetdAdApiService.AuthenticateAsync(request.UserName, request.PassWord);
        if (adUser == null)
            throw new UnauthorizedAccessException("Identifiants invalides.");

        var utilisateur = await _utilisateurRepository.GetByMatriculeAsync(adUser.Matricule);
        if (utilisateur == null)
        {
            _logger.LogWarning("Tentative de connexion refusée : aucun utilisateur trouvé avec le matricule {Matricule}", adUser.Matricule);
            throw new UnauthorizedAccessException("Utilisateur non enregistré dans le système. Veuillez contacter un administrateur.");
        }

        if (!utilisateur.Actif)
            throw new UnauthorizedAccessException("Compte désactivé. Veuillez contacter un administrateur.");

        utilisateur.Login = adUser.Login;
        utilisateur.Nom = adUser.Nom;
        utilisateur.Prenom = adUser.Prenoms;
        utilisateur.Email = adUser.Mail;
        utilisateur.CodeService = adUser.Code_Service;
        utilisateur.LibelleService = adUser.Libelle_Service;
        utilisateur.CodeDepartement = adUser.Code_Departement;
        utilisateur.LibelleDepartement = adUser.Libelle_Departement;
        utilisateur.DerniereConnexion = DateTime.UtcNow;

        var (accessToken, expiresAt) = GenerateJwtToken(utilisateur.Id, utilisateur.Login, utilisateur.Profil.ToString(), utilisateur.Matricule);
        var refreshToken = GenerateRefreshToken();
        utilisateur.RefreshToken = refreshToken;
        utilisateur.RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(int.TryParse(_configuration["JwtSettings:RefreshTokenExpiryMinutes"], out var mins) ? mins : 30);
        utilisateur.SessionStartedAt = DateTime.UtcNow;
        await _utilisateurRepository.UpdateAsync(utilisateur);

        _logger.LogInformation("Utilisateur {Login} authentifié avec succès", utilisateur.Login);

        return new LoginResponse
        {
            AccessToken = accessToken,
            ExpiresAt = expiresAt,
            RefreshToken = refreshToken,
            User = new UserInfoDto
            {
                Id = utilisateur.Id,
                Matricule = utilisateur.Matricule,
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email,
                Role = utilisateur.Profil.ToString()
            }
        };
    }

    public async Task<RefreshResponse> RefreshTokenAsync(string refreshToken)
    {
        var utilisateur = await _utilisateurRepository.GetByRefreshTokenAsync(refreshToken) ?? throw new UnauthorizedAccessException("Refresh token invalide.");

        if (utilisateur.RefreshTokenExpiry < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token expiré.");

        if (!utilisateur.Actif)
            throw new UnauthorizedAccessException("Compte désactivé.");

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var absExpiry = int.TryParse(jwtSettings["AbsoluteExpiryMinutes"], out var absMins) ? absMins : 60;
        if (utilisateur.SessionStartedAt.HasValue && utilisateur.SessionStartedAt.Value.AddMinutes(absExpiry) < DateTime.UtcNow)
        {
            utilisateur.RefreshToken = null;
            utilisateur.RefreshTokenExpiry = null;
            utilisateur.SessionStartedAt = null;
            await _utilisateurRepository.UpdateAsync(utilisateur);
            throw new UnauthorizedAccessException($"Session expirée ({absExpiry} min). Veuillez vous reconnecter.");
        }

        var (accessToken, expiresAt) = GenerateJwtToken(utilisateur.Id, utilisateur.Login, utilisateur.Profil.ToString(), utilisateur.Matricule);
        var newRefreshToken = GenerateRefreshToken();
        utilisateur.RefreshToken = newRefreshToken;
        utilisateur.RefreshTokenExpiry = DateTime.UtcNow.AddMinutes(int.TryParse(jwtSettings["RefreshTokenExpiryMinutes"], out var rtMins) ? rtMins : 30);
        await _utilisateurRepository.UpdateAsync(utilisateur);

        return new RefreshResponse
        {
            AccessToken = accessToken,
            ExpiresAt = expiresAt,
            RefreshToken = newRefreshToken
        };
    }

    public async Task LogoutAsync(string accessToken, Guid userId)
    {
        var utilisateur = await _utilisateurRepository.GetByIdAsync(userId);
        if (utilisateur != null)
        {
            utilisateur.RefreshToken = null;
            utilisateur.RefreshTokenExpiry = null;
            utilisateur.SessionStartedAt = null;
            await _utilisateurRepository.UpdateAsync(utilisateur);
        }
        _logger.LogInformation("Utilisateur {UserId} déconnecté", userId);
    }

    private (string token, DateTime expiresAt) GenerateJwtToken(Guid userId, string login, string role, string? matricule = null)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JwtSettings:SecretKey manquant dans la configuration.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(int.TryParse(jwtSettings["ExpiryMinutes"], out var mins) ? mins : 15);
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, login),
            new Claim(ClaimTypes.Role, role),
            new Claim("userId", userId.ToString())
        };

        if (!string.IsNullOrEmpty(matricule))
            claims.Add(new Claim("matricule", matricule));

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
