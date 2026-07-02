namespace NumeroBordereaux.Domain.Entities;

public class Bordereau
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
}
