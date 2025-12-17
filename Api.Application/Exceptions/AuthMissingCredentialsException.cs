using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class AuthMissingCredentialsException : ExceptionBase
{
    public AuthMissingCredentialsException() : base(
        HttpStatusCode.Unauthorized,
        "Credenciais auxentes. Certifique-se de enviar o email e a senha corretamente."
    ) {}
}
