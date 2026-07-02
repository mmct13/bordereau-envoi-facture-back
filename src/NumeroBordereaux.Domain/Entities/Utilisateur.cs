using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Domain.Entities;

public class Utilisateur
{
    public Guid Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty; // Format BN-YYYY-NNNN
    public string Login { get; set; } = string.Empty;
    public ProfilUtilisateur Profil { get; set; }
    public string Entite { get; set; } = string.Empty;
    public string CodeEntite { get; set; } = string.Empty;
    public bool Actif { get; set; } = true;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DerniereConnexion { get; set; }
    public string? MotDePasseHash { get; set; }
    // AD Properties
    public string? CodeService { get; set; }
    public string? LibelleService { get; set; }
    public string? CodeDepartement { get; set; }
    public string? LibelleDepartement { get; set; }
    // Token Management
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    public DateTime? SessionStartedAt { get; set; }
}
