using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Api.Application.DTOs;
using Api.Domain.Contracts.Services;
using Api.Domain.ValueObjects.Auth;


namespace Api.WebApi.Controllers;


[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    private IAuthService AuthService { get; init; } = authService;


    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuthResult>> Login([FromBody] AuthCredentials credentials)
    {
        var token = await AuthService.Authenticate(credentials);
        var authResult = new AuthResult(token);

        return Ok(authResult);
    }
}
