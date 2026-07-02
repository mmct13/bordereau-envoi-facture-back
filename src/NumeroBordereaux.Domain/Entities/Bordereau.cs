using System.Globalization;
using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Domain.Entities;

public class Bordereau
{
    public Guid Id { get; set; }
    public string NumeroBord { get; set; } = string.Empty; // Format: BE-[CODE_ENTITE]-[YYYY]-[NNNNNN]
    public DateOnly? DateEmissionBord { get; set; }
    public string Emetteur { get; set; } = string.Empty;
    public string EntiteEmettriceBord { get; set; } = string.Empty;
    public string CodeEntiteEmettriceBord { get; set; } = string.Empty;
    public string DestinataireBord { get; set; } = string.Empty;
    public string FonctionDestinataireBord { get; set; } = string.Empty;
    public CategorieClient CategorieClient { get; set; }
    public string ReferenceBord { get; set; } = string.Empty;
    public string ObjetMissionBord { get; set; } = string.Empty;
    public List<PieceTransmise> PiecesJointeBord { get; set; } = new();
    public decimal? MontantTtcBord { get; set; }
    public MentionFinalite MentionFinaliteBord { get; set; }
    public string NomResponsableBord { get; set; } = string.Empty;
    public string FonctionResponsableBord { get; set; } = string.Empty;
    public EtatBordereau EtatBord { get; set; } = EtatBordereau.BROUILLON;
    public DateOnly? DateTransmissionBord { get; set; }
    public DateOnly? DateAccuseBord { get; set; }
    public DateOnly? DateCloture { get; set; }
    public DateOnly? DateArchive { get; set; }
    public string? QrCodeData { get; set; }
    public string? Observations { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty; // Matricule

    // Méthodes métier
    public void ChangerEtat(EtatBordereau nouvelEtat)
    {
        // Valider les transitions d'état autorisées
        var transitionsValides = new Dictionary<EtatBordereau, List<EtatBordereau>>
        {
            { EtatBordereau.BROUILLON, new List<EtatBordereau> { EtatBordereau.VALIDE } },
            { EtatBordereau.VALIDE, new List<EtatBordereau> { EtatBordereau.BROUILLON, EtatBordereau.EMIS } },
            { EtatBordereau.EMIS, new List<EtatBordereau> { EtatBordereau.TRANSMIS } },
            { EtatBordereau.TRANSMIS, new List<EtatBordereau> { EtatBordereau.ACCUSE } },
            { EtatBordereau.ACCUSE, new List<EtatBordereau> { EtatBordereau.CLOTURE } },
            { EtatBordereau.CLOTURE, new List<EtatBordereau> { EtatBordereau.ARCHIVE } },
            { EtatBordereau.ARCHIVE, new List<EtatBordereau>() }
        };

        if (!transitionsValides.TryGetValue(EtatBord, out var valides) || !valides.Contains(nouvelEtat))
        {
            throw new InvalidOperationException($"Transition d'état non autorisée : {EtatBord} → {nouvelEtat}");
        }

        EtatBord = nouvelEtat;
        UpdatedAt = DateTime.UtcNow;
    }

    public static string GenererNumero(string codeEntite, int annee, int sequence)
    {
        return $"BE-{codeEntite}-{annee}-{sequence:D6}";
    }

    public bool EstEnRetardAR()
    {
        if (EtatBord != EtatBordereau.TRANSMIS || !DateTransmissionBord.HasValue)
            return false;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return (today.DayNumber - DateTransmissionBord.Value.DayNumber) > 7;
    }

    public void Valider() => ChangerEtat(EtatBordereau.VALIDE);
    public void Emettre()
    {
        ChangerEtat(EtatBordereau.EMIS);
        DateEmissionBord = DateOnly.FromDateTime(DateTime.UtcNow);
    }
    public void Transmettre()
    {
        ChangerEtat(EtatBordereau.TRANSMIS);
        DateTransmissionBord = DateOnly.FromDateTime(DateTime.UtcNow);
    }
    public void Accuser(DateOnly dateAR, string signataire)
    {
        ChangerEtat(EtatBordereau.ACCUSE);
        DateAccuseBord = dateAR;
        Observations = string.IsNullOrEmpty(Observations) 
            ? $"Accusé reçu par {signataire}" 
            : $"{Observations} | Accusé reçu par {signataire}";
    }
    public void Clore()
    {
        ChangerEtat(EtatBordereau.CLOTURE);
        DateCloture = DateOnly.FromDateTime(DateTime.UtcNow);
    }
    public void Archiver()
    {
        ChangerEtat(EtatBordereau.ARCHIVE);
        DateArchive = DateOnly.FromDateTime(DateTime.UtcNow);
    }
}
