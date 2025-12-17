using Microsoft.Extensions.DependencyInjection;
using Api.Infrastructure.Repositories;
using Api.Domain.Contracts.Base;
using Api.Domain.Contracts.Repositories;


namespace Api.IoC.Dependencies;


public static class RepositoryInjection
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}