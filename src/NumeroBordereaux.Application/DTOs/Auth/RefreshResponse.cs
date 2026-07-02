using System.Text.Json.Serialization;

namespace NumeroBordereaux.Application.DTOs.Auth;

public class RefreshResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    [JsonIgnore]
    public string RefreshToken { get; set; } = string.Empty;
}
