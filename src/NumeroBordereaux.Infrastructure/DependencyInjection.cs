using Microsoft.Extensions.DependencyInjection;
using NumeroBordereaux.Application.Interfaces;
using NumeroBordereaux.Infrastructure.Services;

namespace NumeroBordereaux.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<FileUploadService>();
        services.AddScoped<QrCodeService>();
        services.AddScoped<PdfService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBnetdAdApiService, BnetdAdApiService>();
        return services;
    }
}
