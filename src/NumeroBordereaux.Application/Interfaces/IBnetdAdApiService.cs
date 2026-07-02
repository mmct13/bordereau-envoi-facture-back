using NumeroBordereaux.Application.DTOs.Auth;

namespace NumeroBordereaux.Application.Interfaces;

public interface IBnetdAdApiService
{
    Task<BnetdAdUser?> AuthenticateAsync(string userName, string passWord);
    Task<BnetdAdUser?> SearchByMatriculeAsync(string matricule);
}
