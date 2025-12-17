using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class RecordUpdateException : ExceptionBase
{
    public RecordUpdateException() : base(
        HttpStatusCode.Conflict,
        "Um erro desconhecido ocorreu ao tentar atalizar o registro no banco de dados."
    ) {}
}
