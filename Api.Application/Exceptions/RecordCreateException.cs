using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class RecordCreateException : ExceptionBase
{
    public RecordCreateException() : base(
        HttpStatusCode.InternalServerError,
        "Um erro desconhecido ocorreu ao tentar salvar o registro no banco de dados."
    )
    { }
}
