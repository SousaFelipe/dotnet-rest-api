namespace Api.Application.DTOs;


public class AuthResult(string token)
{
    public string Token { get; set; } = token;
}
