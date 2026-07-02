using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Application.DTOs;
using NumeroBordereaux.Domain.Entities;
using NumeroBordereaux.Domain.Enums;
using NumeroBordereaux.Infrastructure.Services;
using NumeroBordereaux.Persistence.Data;
using System.Security.Claims;

namespace NumeroBordereaux.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BordereauxController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly FileUploadService _fileUploadService;
    private readonly PdfService _pdfService;

    public BordereauxController(ApplicationDbContext context, FileUploadService fileUploadService, PdfService pdfService)
    {
        _context = context;
        _fileUploadService = fileUploadService;
        _pdfService = pdfService;
    }

    // GET: api/Bordereaux
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bordereau>>> GetBordereaux()
    {
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var userCodeEntite = User.FindFirst("CodeEntite")?.Value;

        IQueryable<Bordereau> query = _context.Bordereaux.Include(b => b.PiecesJointeBord);

        if (userRole == ProfilUtilisateur.AGENT_EMETTEUR.ToString())
        {
            query = query.Where(b => b.CodeEntiteEmettriceBord == userCodeEntite);
        }
        else if (userRole == ProfilUtilisateur.VALIDEUR.ToString())
        {
            query = query.Where(b => b.CodeEntiteEmettriceBord.StartsWith(userCodeEntite.Substring(0, Math.Min(4, userCodeEntite.Length))));
        }

        return await query.ToListAsync();
    }

    // GET: api/Bordereaux/5
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Bordereau>> GetBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux
            .Include(b => b.PiecesJointeBord)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bordereau == null)
        {
            return NotFound();
        }

        return bordereau;
    }

    // PUT: api/Bordereaux/5
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> PutBordereau(Guid id, Bordereau bordereau)
    {
        if (id != bordereau.Id)
        {
            return BadRequest();
        }

        if (bordereau.EtatBord != EtatBordereau.BROUILLON)
        {
            return BadRequest("Seuls les bordereaux en brouillon peuvent être modifiés.");
        }

        _context.Entry(bordereau).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            await JournaliserAction(bordereau, ActionType.MODIFICATION, "Modification du bordereau");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BordereauExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Bordereaux
    [HttpPost]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<ActionResult<Bordereau>> PostBordereau(Bordereau bordereau)
    {
        bordereau.Id = Guid.NewGuid();
        bordereau.CreatedAt = DateTime.UtcNow;
        bordereau.UpdatedAt = DateTime.UtcNow;
        bordereau.CreatedBy = User.FindFirst("Matricule")?.Value ?? "";
        bordereau.EtatBord = EtatBordereau.BROUILLON;

        _context.Bordereaux.Add(bordereau);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.CREATION, "Création du bordereau");

        return CreatedAtAction(nameof(GetBordereau), new { id = bordereau.Id }, bordereau);
    }

    // POST: api/Bordereaux/5/pieces
    [HttpPost("{id:guid}/pieces")]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<ActionResult<PieceTransmise>> AjouterPiece(Guid id, IFormFile fichier, int nbExemplaires, string? observations)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        if (bordereau.EtatBord != EtatBordereau.BROUILLON)
        {
            return BadRequest("Impossible d'ajouter une pièce à un bordereau non en brouillon.");
        }

        var piece = await _fileUploadService.TraiterFichierAsync(fichier, id);
        piece.BordereauId = id;
        piece.NbExemplaires = nbExemplaires;
        piece.ObservationsPie = observations;
        piece.IdPiece = (bordereau.PiecesJointeBord?.Count ?? 0) + 1;

        _context.PiecesTransmises.Add(piece);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.UPLOAD_PIECE_JOINTE, $"Ajout de la pièce : {piece.NomPie}", piece.TailleOctets, piece.TypeMime, piece.HashSha256);

        return CreatedAtAction(nameof(GetBordereau), new { id }, piece);
    }

    // DELETE: api/Bordereaux/5
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> DeleteBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        if (bordereau.EtatBord != EtatBordereau.BROUILLON)
        {
            return BadRequest("Seuls les bordereaux en brouillon peuvent être supprimés.");
        }

        _context.Bordereaux.Remove(bordereau);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.SUPPRESSION, "Suppression du bordereau");

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/valider
    [HttpPatch("{id:guid}/valider")]
    [Authorize(Roles = nameof(ProfilUtilisateur.VALIDEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> ValiderBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.Valider();
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.VALIDATION, "Validation du bordereau");

        // Émettre automatiquement après validation
        await EmettreBordereauInterne(bordereau);

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/rejeter
    [HttpPatch("{id:guid}/rejeter")]
    [Authorize(Roles = nameof(ProfilUtilisateur.VALIDEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> RejeterBordereau(Guid id, RejetBordereauRequest request)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.ChangerEtat(EtatBordereau.BROUILLON);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.REJET, $"Rejet : {request.Motif} - {request.Commentaire}", motifRejet: request.Motif.ToString(), commentaireRejet: request.Commentaire);

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/transmettre
    [HttpPatch("{id:guid}/transmettre")]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> TransmettreBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.Transmettre();
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.TRANSMISSION, "Transmission du bordereau");

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/accuser
    [HttpPatch("{id:guid}/accuser")]
    [Authorize(Roles = nameof(ProfilUtilisateur.SUPERVISEUR_SFR) + "," + nameof(ProfilUtilisateur.SUPERVISEUR_COURRIER) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> AccuserReception(Guid id, AccuserReceptionRequest request)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.Accuser(request.DateAccuse, request.Signataire);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.ACCUSE_RECEPTION, $"Accusé de réception par {request.Signataire}");

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/clore
    [HttpPatch("{id:guid}/clore")]
    [Authorize(Roles = nameof(ProfilUtilisateur.SUPERVISEUR_SFR) + "," + nameof(ProfilUtilisateur.SUPERVISEUR_COURRIER) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> CloreBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.Clore();
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.CLOTURE, "Clôture du bordereau");

        return NoContent();
    }

    // PATCH: api/Bordereaux/5/archiver
    [HttpPatch("{id:guid}/archiver")]
    [Authorize(Roles = nameof(ProfilUtilisateur.SUPERVISEUR_SFR) + "," + nameof(ProfilUtilisateur.SUPERVISEUR_COURRIER) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<IActionResult> ArchiverBordereau(Guid id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);
        if (bordereau == null)
        {
            return NotFound();
        }

        bordereau.Archiver();
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.ARCHIVAGE, "Archivage du bordereau");

        return NoContent();
    }

    // GET: api/Bordereaux/5/pdf
    [HttpGet("{id:guid}/pdf")]
    public async Task<IActionResult> GetPdf(Guid id)
    {
        var bordereau = await _context.Bordereaux
            .Include(b => b.PiecesJointeBord)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bordereau == null)
        {
            return NotFound();
        }

        var pdfBytes = _pdfService.GenerateBordereauPdf(bordereau);
        return File(pdfBytes, "application/pdf", $"Bordereau_{bordereau.NumeroBord}.pdf");
    }

    // GET: api/Bordereaux/5/pieces/10/telecharger
    [HttpGet("{bordereauId:guid}/pieces/{pieceId:int}/telecharger")]
    public async Task<IActionResult> TelechargerPiece(Guid bordereauId, int pieceId)
    {
        var piece = await _context.PiecesTransmises
            .FirstOrDefaultAsync(p => p.BordereauId == bordereauId && p.Id == pieceId);

        if (piece == null)
        {
            return NotFound("Pièce non trouvée.");
        }

        if (string.IsNullOrEmpty(piece.CheminFichier))
        {
            return NotFound("Aucun fichier associé à cette pièce.");
        }

        if (!System.IO.File.Exists(piece.CheminFichier))
        {
            return NotFound("Fichier introuvable sur le disque.");
        }

        var fileBytes = await System.IO.File.ReadAllBytesAsync(piece.CheminFichier);
        var fileName = piece.TitreDocumentPie ?? $"piece_{piece.Id}{Path.GetExtension(piece.CheminFichier)}";
        
        return File(fileBytes, piece.TypeMime ?? "application/octet-stream", fileName);
    }

    // GET: api/Bordereaux/stats
    [HttpGet("stats")]
    [Authorize(Roles = nameof(ProfilUtilisateur.SUPERVISEUR_SFR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<ActionResult<object>> GetStats()
    {
        var stats = new
        {
            Total = await _context.Bordereaux.CountAsync(),
            ParEtat = await _context.Bordereaux
                .GroupBy(b => b.EtatBord)
                .Select(g => new { Etat = g.Key, Count = g.Count() })
                .ToListAsync(),
            EnRetard = await _context.Bordereaux
                .CountAsync(b => b.EtatBord == EtatBordereau.TRANSMIS && 
                    b.DateTransmissionBord.HasValue && 
                    (DateOnly.FromDateTime(DateTime.UtcNow).DayNumber - b.DateTransmissionBord.Value.DayNumber) > 7)
        };
        return Ok(stats);
    }

    // GET: api/Bordereaux/numero/prochain
    [HttpGet("numero/prochain")]
    [Authorize(Roles = nameof(ProfilUtilisateur.AGENT_EMETTEUR) + "," + nameof(ProfilUtilisateur.ADMINISTRATEUR))]
    public async Task<ActionResult<string>> GetProchainNumero([FromQuery] string codeEntite)
    {
        var annee = DateOnly.FromDateTime(DateTime.UtcNow).Year;
        var sequence = await _context.SequencesNumerotation
            .FirstOrDefaultAsync(s => s.CodeEntite == codeEntite && s.Annee == annee);

        if (sequence == null)
        {
            sequence = new SequenceNumerotation { CodeEntite = codeEntite, Annee = annee, DerniereValeur = 0 };
            _context.SequencesNumerotation.Add(sequence);
        }

        sequence.DerniereValeur++;
        await _context.SaveChangesAsync();

        var numero = Bordereau.GenererNumero(codeEntite, annee, sequence.DerniereValeur);
        return Ok(numero);
    }

    private bool BordereauExists(Guid id)
    {
        return _context.Bordereaux.Any(e => e.Id == id);
    }

    private async Task EmettreBordereauInterne(Bordereau bordereau)
    {
        var sequence = await _context.SequencesNumerotation
            .FirstOrDefaultAsync(s => s.CodeEntite == bordereau.CodeEntiteEmettriceBord && s.Annee == DateOnly.FromDateTime(DateTime.UtcNow).Year);

        if (sequence == null)
        {
            sequence = new SequenceNumerotation { CodeEntite = bordereau.CodeEntiteEmettriceBord, Annee = DateOnly.FromDateTime(DateTime.UtcNow).Year, DerniereValeur = 0 };
            _context.SequencesNumerotation.Add(sequence);
        }

        sequence.DerniereValeur++;
        bordereau.Emettre();
        bordereau.NumeroBord = Bordereau.GenererNumero(bordereau.CodeEntiteEmettriceBord, DateOnly.FromDateTime(DateTime.UtcNow).Year, sequence.DerniereValeur);
        await _context.SaveChangesAsync();
        await JournaliserAction(bordereau, ActionType.EMISSION, $"Émission du bordereau : {bordereau.NumeroBord}");
    }

    private async Task JournaliserAction(Bordereau bordereau, ActionType actionType, string action, long? tailleOctets = null, string? typeMime = null, string? hashSha256 = null, string? motifRejet = null, string? commentaireRejet = null)
    {
        var journal = new JournalEntry
        {
            Id = Guid.NewGuid(),
            Horodatage = DateTime.UtcNow,
            Agent = User.FindFirst(ClaimTypes.Name)?.Value ?? "",
            MatriculeAgent = User.FindFirst("Matricule")?.Value ?? "",
            CodeEntite = User.FindFirst("CodeEntite")?.Value ?? "",
            Action = action,
            ActionType = actionType,
            NumeroBordereau = bordereau.NumeroBord,
            StatutAvant = bordereau.EtatBord,
            StatutApres = bordereau.EtatBord,
            AdresseIP = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "",
            TailleOctets = tailleOctets,
            TypeMime = typeMime,
            HashSha256 = hashSha256,
            MotifRejet = motifRejet,
            CommentaireRejet = commentaireRejet
        };

        _context.Journal.Add(journal);
        await _context.SaveChangesAsync();
    }
}
