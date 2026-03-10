using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MikePhones.Application.DTOs.Users;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await userService.GetAllAsync(cancellationToken);
        return Ok(users);
    }
}
