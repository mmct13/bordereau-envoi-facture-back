using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Domain.Entities;

public class Entite
{
    public string Id { get; set; } = string.Empty;
    public string CodeEnt { get; set; } = string.Empty;
    public string LibelleEnt { get; set; } = string.Empty;
    public string PoleEnt { get; set; } = string.Empty;
    public TypeEntite Type { get; set; }
}
