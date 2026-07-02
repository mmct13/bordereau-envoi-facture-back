namespace NumeroBordereaux.Domain.Entities;

public class SequenceNumerotation
{
    public int Id { get; set; }
    public string CodeEntite { get; set; } = string.Empty;
    public int Annee { get; set; }
    public int DerniereValeur { get; set; } = 0;
}
