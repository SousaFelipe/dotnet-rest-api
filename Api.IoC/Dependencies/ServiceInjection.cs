using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Api.Application.Services;
using Api.Domain.Contracts.Services;
using Api.Domain.Configurations;
using Api.Domain.Services;


namespace Api.IoC.Dependencies;


public static class ServiceInjection
{
    public static void AddServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITokenService>(_ =>
        {
            var settings = ApiConfiguration.GetJwtSettings(configuration);
            return new TokenService(settings);
        });

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
    }
}
