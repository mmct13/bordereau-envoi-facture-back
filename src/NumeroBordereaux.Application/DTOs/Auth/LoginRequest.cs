namespace NumeroBordereaux.Application.DTOs.Auth;

public class LoginRequest
{
    public string UserName { get; set; } = string.Empty;
    public string PassWord { get; set; } = string.Empty;
}
