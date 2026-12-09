using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/roles")]
public class AdminRolesController : ControllerBase
{
    private readonly OutpostDbContext _db;
    private readonly IAdminRoleService _roleService;
    public AdminRolesController(OutpostDbContext db, IAdminRoleService roleService)
    {
        _db = db;
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAll()
    {
        var roles = await _roleService.GetAllAsync();
        return Ok(roles);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoleDto>> GetByRoleIdAsync([FromRoute] int id)
    {
        RoleDto? role = await _roleService.FindRoleByIdAsync(id);

        if (role == null)
        {
            return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(role);
    }

    //[HttpGet("{id:int}/users")]
    //public async Task<ActionResult<RoleDto>> GetRoleByIdAsync([FromRoute] int roleId)
    //{
    //    RoleDto? role = await _roleService.GetRoleByIdAsync(roleId);
    //}

    [HttpGet("{id:int}/users")]
    public async Task<ActionResult<List<AdminUserDto?>>> GetRoleByIdAsync([FromRoute] int id)
    {
        // Step 1 - Check if role exists. If role doesn't exist, return an error 404.

        RoleDto? role = await _roleService.FindRoleByIdAsync(id);

        if (role == null)
        {
            return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
        }

        // Step 2 - Get users by roleId.

        List<AdminUserDto> users = await _roleService.GetRoleByIdAsync(id);

        if (users == null)
        {
            return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(users);
    }
}