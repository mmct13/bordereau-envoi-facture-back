using NumeroBordereaux.Domain.Entities;

namespace NumeroBordereaux.Application.Interfaces;

public interface IUtilisateurRepository
{
    Task<Utilisateur?> GetByMatriculeAsync(string matricule);
    Task<Utilisateur?> GetByIdAsync(Guid id);
    Task<Utilisateur?> GetByRefreshTokenAsync(string refreshToken);
    Task UpdateAsync(Utilisateur utilisateur);
    Task AddAsync(Utilisateur utilisateur);
}
