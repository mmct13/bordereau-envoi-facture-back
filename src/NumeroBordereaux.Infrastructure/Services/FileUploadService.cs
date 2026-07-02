using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using NumeroBordereaux.Domain.Entities;

namespace NumeroBordereaux.Infrastructure.Services;

public class FileUploadService(IConfiguration configuration)
{
    private readonly List<string> _extensionsAutorisees = new() { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
    private readonly Dictionary<string, List<byte[]>> _signaturesFichiers = new()
    {
        { ".pdf", new List<byte[]> { new byte[] { 0x25, 0x50, 0x44, 0x46 } } },
        { ".doc", new List<byte[]> { new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } } },
        { ".xls", new List<byte[]> { new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 } } },
        { ".docx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } },
        { ".xlsx", new List<byte[]> { new byte[] { 0x50, 0x4B, 0x03, 0x04 } } }
    };

    public async Task<PieceTransmise> TraiterFichierAsync(IFormFile fichier, Guid bordereauId)
    {
        // 1. Vérification fichier non vide
        if (fichier == null || fichier.Length == 0)
            throw new ArgumentException("Le fichier ne peut pas être vide.");

        // 2. Vérification taille
        var maxSizeMo = configuration.GetValue<int>("FileUpload:MaxFileSizeMb", 10);
        var maxSizeOctets = maxSizeMo * 1024 * 1024;
        if (fichier.Length > maxSizeOctets)
            throw new ArgumentException($"La taille du fichier dépasse la limite autorisée de {maxSizeMo} Mo.");

        // 3. Vérification extension
        var extension = Path.GetExtension(fichier.FileName).ToLowerInvariant();
        if (!_extensionsAutorisees.Contains(extension))
            throw new ArgumentException("Extension de fichier non autorisée.");

        // Lire le contenu du fichier
        await using var stream = fichier.OpenReadStream();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);
        var contenu = memoryStream.ToArray();

        // 4. Vérification signature (magic numbers)
        if (!VerifierSignatureFichier(contenu, extension))
            throw new ArgumentException("La signature du fichier ne correspond pas à son extension.");

        // 5. Vérification type MIME (simple check)
        var typeMimeAttendu = ObtenirTypeMime(extension);
        if (fichier.ContentType != typeMimeAttendu)
            throw new ArgumentException("Le type MIME du fichier ne correspond pas à son extension.");

        // 6. Calcul du hash SHA256
        var hashSha256 = CalculerHashSha256(contenu);

        // 7. Créer le dossier et enregistrer le fichier sur le disque
        var storagePath = configuration.GetValue<string>("FileUpload:StoragePath", "./uploads");
        var bordereauDir = Path.Combine(storagePath, bordereauId.ToString());
        Directory.CreateDirectory(bordereauDir); // Créer le dossier si il n'existe pas

        // Générer un nom de fichier unique
        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var cheminFichier = Path.Combine(bordereauDir, uniqueFileName);

        // Écrire le fichier sur le disque
        await File.WriteAllBytesAsync(cheminFichier, contenu);

        return new PieceTransmise
        {
            NomPie = Path.GetFileNameWithoutExtension(fichier.FileName),
            TitreDocumentPie = fichier.FileName,
            TailleOctets = fichier.Length,
            TypeMime = typeMimeAttendu,
            HashSha256 = hashSha256,
            CheminFichier = cheminFichier, // Stocker le chemin au lieu du contenu binaire
            ContenuFichier = null // Ne plus stocker le contenu en base
        };
    }

    private bool VerifierSignatureFichier(byte[] contenu, string extension)
    {
        if (!_signaturesFichiers.TryGetValue(extension, out var signatures))
            return false;

        foreach (var signature in signatures)
        {
            if (contenu.Length >= signature.Length)
            {
                var match = true;
                for (var i = 0; i < signature.Length; i++)
                {
                    if (contenu[i] != signature[i])
                    {
                        match = false;
                        break;
                    }
                }
                if (match)
                    return true;
            }
        }
        return false;
    }

    private string ObtenirTypeMime(string extension) => extension switch
    {
        ".pdf" => "application/pdf",
        ".doc" => "application/msword",
        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ".xls" => "application/vnd.ms-excel",
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        _ => "application/octet-stream"
    };

    private string CalculerHashSha256(byte[] contenu)
    {
        using var sha256 = SHA256.Create();
        var hashBytes = sha256.ComputeHash(contenu);
        var sb = new StringBuilder();
        foreach (var b in hashBytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}