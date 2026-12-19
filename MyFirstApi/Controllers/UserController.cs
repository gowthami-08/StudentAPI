//Provides the Admin-only API to change user roles.

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Constants;
using MyFirstApi.DTOs;
using MyFirstApi.Interfaces;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }
    /// <summary>
    /// Changes the role assigned to an existing user.
    /// Only Admin users can perfrom this operation
    /// </summary>
    /// <param name="id"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("{id}/role")]
    public async Task<IActionResult> ChangeRole(
        int id,
        [FromBody] ChangeUserRoleDto dto)
    {
        try
        {
            bool updated = await _userService.ChangeRoleAsync(
                id, dto.Role);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(new
            {
                message = $"User role successfully changed to {dto.Role}."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}