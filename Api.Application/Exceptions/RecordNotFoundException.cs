using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class RecordNotFoundException : ExceptionBase
{
    public RecordNotFoundException() : base(
        HttpStatusCode.NotFound,
        "O registro que você está buscando não existe no banco de dados."
    )
    { }
}
