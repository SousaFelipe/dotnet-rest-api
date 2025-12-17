using Api.Domain.Entities;


namespace Api.Domain.Contracts.Services;


public interface ITokenService
{
    public string GenerateToken(User user);
}