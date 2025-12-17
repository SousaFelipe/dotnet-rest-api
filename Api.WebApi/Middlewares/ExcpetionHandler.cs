using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Api.Application.Exceptions;
using Api.Domain.Contracts.Base;


namespace Api.WebApi.Middlewares;


public class ExcpetionHandler() : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ExceptionBase apiException)
        {
            httpContext.Response.StatusCode = (int)apiException.StatusCode;
            return await TryWriteResponseWithException(
                apiException.GetDetails(), httpContext, cancellationToken);
        }

        var defaultException = InternalServerException.Build();

        httpContext.Response.StatusCode = (int)defaultException.StatusCode;
        return await TryWriteResponseWithException(
            defaultException.GetDetails(), httpContext, cancellationToken);
    }


    private static async Task<bool> TryWriteResponseWithException(
        ProblemDetails details,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        try
        {
            await httpContext.Response.WriteAsJsonAsync(details, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
