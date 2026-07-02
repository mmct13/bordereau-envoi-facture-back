using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Application.Interfaces;
using NumeroBordereaux.Domain.Entities;
using NumeroBordereaux.Persistence.Data;

namespace NumeroBordereaux.Persistence.Repositories;

public class UtilisateurRepository : IUtilisateurRepository
{
    private readonly ApplicationDbContext _context;

    public UtilisateurRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Utilisateur utilisateur)
    {
        _context.Utilisateurs.Add(utilisateur);
        await _context.SaveChangesAsync();
    }

    public async Task<Utilisateur?> GetByIdAsync(Guid id)
    {
        return await _context.Utilisateurs.FindAsync(id);
    }

    public async Task<Utilisateur?> GetByMatriculeAsync(string matricule)
    {
        return await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Matricule == matricule);
    }

    public async Task<Utilisateur?> GetByRefreshTokenAsync(string refreshToken)
    {
        return await _context.Utilisateurs.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
    }

    public async Task UpdateAsync(Utilisateur utilisateur)
    {
        _context.Utilisateurs.Update(utilisateur);
        await _context.SaveChangesAsync();
    }
}
