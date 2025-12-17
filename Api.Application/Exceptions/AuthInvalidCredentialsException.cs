using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class AuthInvalidCredentialsException : ExceptionBase
{
    public AuthInvalidCredentialsException() : base(
        HttpStatusCode.Unauthorized,
        "As credenciais de acesso fornecidas estão inválidas."
    ) {}
}
