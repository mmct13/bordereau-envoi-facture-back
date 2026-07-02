using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Application.DTOs;

public class RejetBordereauRequest
{
    public MotifRejet Motif { get; set; }
    public string Commentaire { get; set; } = string.Empty;
}
