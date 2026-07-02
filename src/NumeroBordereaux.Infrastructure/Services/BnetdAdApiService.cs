using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Logging;
using NumeroBordereaux.Application.DTOs.Auth;
using NumeroBordereaux.Application.Interfaces;

namespace NumeroBordereaux.Infrastructure.Services;

public class BnetdAdApiService : IBnetdAdApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BnetdAdApiService> _logger;

    public BnetdAdApiService(HttpClient httpClient, ILogger<BnetdAdApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<BnetdAdUser?> AuthenticateAsync(string userName, string passWord)
    {
        try
        {
            var hasSpecialChars = passWord.Any(c => !char.IsLetterOrDigit(c));
            var hasColon = passWord.Contains(':');
            var hasNonAscii = passWord.Any(c => c > 127);
            _logger.LogInformation(
                "Tentative auth AD User : {User}, PasswordLength : {PwdLen}, " +
                "HasSpecialChars : {HasSpecial}, HasColon : {HasColon}, HasNonAscii : {HasNonAscii}",
                userName, passWord.Length, hasSpecialChars, hasColon, hasNonAscii);

            var rawCredentials = $"{userName}:{passWord}";
            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(rawCredentials));

            var requestUrl = new Uri(_httpClient.BaseAddress!, "authenticate");
            _logger.LogInformation("Appel BNETD AD API : GET {Url}", requestUrl);

            using var request = new HttpRequestMessage(HttpMethod.Get, "authenticate");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var responseHeaders = string.Join("; ", response.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"));
                _logger.LogWarning(
                    "BNETD AD API ECHEC User : {User}, StatusCode : {StatusCode}, " +
                    "ReasonPhrase : {Reason}, ResponseBody : {Body}, ResponseHeaders : [{Headers}]",
                    userName, (int)response.StatusCode, response.ReasonPhrase,
                    string.IsNullOrWhiteSpace(responseBody) ? "(vide)" : responseBody, responseHeaders);
                return null;
            }

            var rawJson = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("BNETD AD API OK User : {User}, ResponseBody : {Body}", userName, rawJson);

            var adUser = System.Text.Json.JsonSerializer.Deserialize<BnetdAdUser>(rawJson, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return adUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'appel à l'API BNETD AD pour l'utilisateur {User}", userName);
            return null;
        }
    }

    public async Task<BnetdAdUser?> SearchByMatriculeAsync(string matricule)
    {
        try
        {
            var cleanMatricule = matricule.Trim().ToUpperInvariant();
            _logger.LogInformation("Recherche AD pour le matricule {Matricule} (nettoyé: {CleanMatricule})", matricule, cleanMatricule);

            using var request = new HttpRequestMessage(HttpMethod.Get, "userdata");
            request.Headers.Add("matricule", cleanMatricule);

            var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("BNETD AD API /userdata a retourné {StatusCode} pour le matricule {Matricule}. Body: {Body}", response.StatusCode, cleanMatricule, body);
                return null;
            }

            _logger.LogInformation("BNETD AD API /userdata a retourné un succès pour le matricule {Matricule}. Body: {Body}", cleanMatricule, body);
            BnetdAdUser? adUser = null;
            try
            {
                adUser = System.Text.Json.JsonSerializer.Deserialize<BnetdAdUser>(body, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (System.Text.Json.JsonException)
            {
                var adUsers = System.Text.Json.JsonSerializer.Deserialize<List<BnetdAdUser>>(body, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                adUser = adUsers?.FirstOrDefault();
            }

            if (adUser == null || string.IsNullOrEmpty(adUser.Matricule))
            {
                _logger.LogWarning("BNETD AD API /userdata a retourné un objet vide ou invalide pour le matricule {Matricule}", cleanMatricule);
                return null;
            }
            return adUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la recherche AD pour le matricule {Matricule}", matricule);
            return null;
        }
    }
}
