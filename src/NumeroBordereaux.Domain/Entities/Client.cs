using NumeroBordereaux.Domain.Enums;

namespace NumeroBordereaux.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string NomEntreprise { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public CategorieClient IdCategorie { get; set; }
}
