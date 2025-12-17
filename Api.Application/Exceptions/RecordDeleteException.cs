using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class RecordDeleteException : ExceptionBase
{
    public RecordDeleteException() : base(
        HttpStatusCode.InternalServerError,
        "Um erro desconhecido ocorreu ao tentar remover o registro do banco de dados."
    )
    { }
}
