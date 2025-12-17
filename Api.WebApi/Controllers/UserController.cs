using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Api.Application.DTOs;
using Api.Application.Mappings;
using Api.Domain.Contracts.Services;
using Api.Domain.ValueObjects.User;


namespace Api.WebApi.Controllers;


[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    private IUserService UserService { get; init; } = userService;


    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResult>> Create([FromBody] UserCreate userCreate)
    {
        var createdUser = await UserService.CreateUser(userCreate);
        var userResult = UserMapper.ToResult(createdUser);

        return CreatedAtAction(
            nameof(Find),
            new { createdUser.Id },
            userResult
        );
    }


    [HttpGet("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(UserResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResult?>> Find(long id)
    {
        var user = await UserService.FindUser("Id", id);
        var userResult = UserMapper.ToResult(user);
        
        return Ok(userResult);
    }


    [HttpGet("{page}/{limit}")]
    [Authorize]
    [ProducesResponseType(typeof(PagedResult<UserResult>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public ActionResult ReadPaged(int page, int limit)
    {
        var users = UserService.ReadPagedUsers(page, limit)
            .ToList()
            .ConvertAll(UserMapper.ToResult);

        var total = UserService.CountUsers();
        var pagedResult = new PagedResult<UserResult?>(users, total, page, limit);

        return Ok(pagedResult);
    }


    [HttpPut("{id}")]
    [Authorize]
    [ProducesResponseType(typeof(UserResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResult>> Update(long id, [FromBody] UserUpdate userUpdate)
    {
        var updatedUser = await UserService.UpdateUser(id, userUpdate);
        var updatedResult = UserMapper.ToResult(updatedUser);
        
        return Ok(updatedResult);
    }


    [HttpDelete("{id}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ExceptionResult), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> Delete(long id)
    {
        await UserService.DeleteUser(id);
        return Ok();
    }
}
