using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class InvalidRequestException : ExceptionBase
{
    public InvalidRequestException() : base(
        HttpStatusCode.BadRequest,
        "Um ou mais parâmetros obrigatórios estão faltando ou são inválidos."
    )
    { }
}
