using Api.Application.Exceptions;
using Api.Domain.Contracts.Repositories;
using Api.Domain.Contracts.Services;
using Api.Domain.ValueObjects.Auth;


namespace Api.Application.Services;


public class AuthService(
    IUserRepository userRepository,
    ITokenService tokenService) : IAuthService
{
    private ITokenService TokenService { get; init; } = tokenService;
    private IUserRepository UserRepository { get; init; } = userRepository;


    public async Task<string> Authenticate(AuthCredentials credentials)
    {
        if (credentials.Email == null || credentials.Password == null)
        {
            throw new AuthMissingCredentialsException();
        }

        var user = await UserRepository.FindBy("email", credentials.Email)
            ?? throw new AuthInvalidCredentialsException();

        if (!user.VerifyPassword(credentials.Password))
        {
            throw new AuthInvalidCredentialsException();
        }

        return TokenService.GenerateToken(user);
    }
}
