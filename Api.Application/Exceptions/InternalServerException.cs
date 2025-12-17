using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class InternalServerException : ExceptionBase
{
    public InternalServerException() : base(
        HttpStatusCode.InternalServerError,
        "Um erro desconhecido ocorreu ao processar a requisição."
    )
    { }


    public static InternalServerException Build()
    {
        return new InternalServerException();
    }
}
