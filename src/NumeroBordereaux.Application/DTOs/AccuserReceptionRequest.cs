namespace NumeroBordereaux.Application.DTOs;

public class AccuserReceptionRequest
{
    public DateOnly DateAccuse { get; set; }
    public string Signataire { get; set; } = string.Empty;
}
