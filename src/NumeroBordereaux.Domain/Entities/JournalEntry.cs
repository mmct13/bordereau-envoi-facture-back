using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Domain.Entities;

public class JournalEntry
{
    public Guid Id { get; set; }
    public DateTime Horodatage { get; set; } = DateTime.UtcNow;
    public string Agent { get; set; } = string.Empty;
    public string MatriculeAgent { get; set; } = string.Empty;
    public string CodeEntite { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public ActionType ActionType { get; set; }
    public string? NumeroBordereau { get; set; }
    public EtatBordereau? StatutAvant { get; set; }
    public EtatBordereau? StatutApres { get; set; }
    public string AdresseIP { get; set; } = string.Empty;
    public string? MotifRejet { get; set; }
    public string? CommentaireRejet { get; set; }

    // Métadonnées pièces jointes
    public long? TailleOctets { get; set; }
    public string? TypeMime { get; set; }
    public string? HashSha256 { get; set; }
}
