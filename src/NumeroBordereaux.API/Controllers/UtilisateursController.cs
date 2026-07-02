using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Domain.Entities;
using NumeroBordereaux.Domain.Enums;
using NumeroBordereaux.Persistence.Data;

namespace NumeroBordereaux.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = nameof(ProfilUtilisateur.ADMINISTRATEUR))]
public class UtilisateursController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UtilisateursController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Utilisateurs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateurs()
    {
        return await _context.Utilisateurs.ToListAsync();
    }

    // GET: api/Utilisateurs/5
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Utilisateur>> GetUtilisateur(Guid id)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null)
        {
            return NotFound();
        }
        return utilisateur;
    }

    // GET: api/Utilisateurs/me
    [HttpGet("me")]
    [AllowAnonymous]
    public async Task<ActionResult<Utilisateur>> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();

        var utilisateur = await _context.Utilisateurs.FindAsync(Guid.Parse(userIdClaim));
        if (utilisateur == null) return NotFound();

        return utilisateur;
    }

    // PUT: api/Utilisateurs/5
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> PutUtilisateur(Guid id, Utilisateur utilisateur)
    {
        if (id != utilisateur.Id) return BadRequest();
        _context.Entry(utilisateur).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UtilisateurExists(id)) return NotFound();
            else throw;
        }
        return NoContent();
    }

    // POST: api/Utilisateurs
    [HttpPost]
    public async Task<ActionResult<Utilisateur>> PostUtilisateur(Utilisateur utilisateur, string motDePasse)
    {
        utilisateur.Id = Guid.NewGuid();
        utilisateur.DateCreation = DateTime.UtcNow;
        utilisateur.Actif = true;
        utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasse);

        _context.Utilisateurs.Add(utilisateur);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUtilisateur), new { id = utilisateur.Id }, utilisateur);
    }

    // DELETE: api/Utilisateurs/5
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUtilisateur(Guid id)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null) return NotFound();
        utilisateur.Actif = false;
        _context.Entry(utilisateur).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PATCH: api/Utilisateurs/5/activer
    [HttpPatch("{id:guid}/activer")]
    public async Task<IActionResult> ActiverUtilisateur(Guid id)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null) return NotFound();
        utilisateur.Actif = true;
        _context.Entry(utilisateur).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool UtilisateurExists(Guid id)
    {
        return _context.Utilisateurs.Any(e => e.Id == id);
    }
}
