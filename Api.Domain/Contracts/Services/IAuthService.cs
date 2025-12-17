using Api.Domain.Contracts.Base;
using Api.Domain.ValueObjects.Auth;


namespace Api.Domain.Contracts.Services;


public interface IAuthService : IService
{
    public Task<string> Authenticate(AuthCredentials credentials);
}