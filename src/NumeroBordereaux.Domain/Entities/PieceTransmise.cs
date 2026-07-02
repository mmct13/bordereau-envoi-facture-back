namespace NumeroBordereaux.Domain.Entities;

public class PieceTransmise
{
    public int Id { get; set; }
    public int IdPiece { get; set; } // Numéro d'ordre dans la liste
    public string NomPie { get; set; } = string.Empty; // Libellé de la pièce
    public int NbExemplaires { get; set; }
    public string? ObservationsPie { get; set; }
    public string? TitreDocumentPie { get; set; }

    // Champs pour pièces jointes (sécurité)
    public long? TailleOctets { get; set; }
    public string? TypeMime { get; set; }
    public string? HashSha256 { get; set; }
    public string? CheminFichier { get; set; } // Chemin de stockage (si stockage disque)
    public byte[]? ContenuFichier { get; set; } // Contenu binaire (si stockage DB)

    public Guid BordereauId { get; set; }
    public Bordereau Bordereau { get; set; } = null!;
}
