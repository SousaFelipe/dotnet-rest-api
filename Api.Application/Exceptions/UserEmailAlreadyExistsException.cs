using System.Net;
using Api.Domain.Contracts.Base;


namespace Api.Application.Exceptions;


public class UserEmailAlreadyExistsException(string email) : ExceptionBase(
    HttpStatusCode.Conflict,
    $"O email {email} já está em uso."
) { }
