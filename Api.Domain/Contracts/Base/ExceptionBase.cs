using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace Api.Domain.Contracts.Base;


public abstract class ExceptionBase(HttpStatusCode statusCode, string message)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; private init; } = statusCode;


    public ProblemDetails GetDetails()
    {
        return new ProblemDetails
        {
            Status = (int)StatusCode,
            Title = StatusCode.ToString(),
            Detail = Message
        };
    }
}
