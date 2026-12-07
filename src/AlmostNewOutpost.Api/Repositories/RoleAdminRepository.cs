using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories;

public class RoleAdminRepository : IRoleAdminRepository
{
    private readonly OutpostDbContext _db;

    public RoleAdminRepository(OutpostDbContext db)
    {
        _db = db;
    }

    public async Task<List<RoleDto>> GetAllAsync()
    {
        List<RoleDto> roles = await _db.Roles
            .OrderBy(role => role.RoleId)
            .Select(role => new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName })
            .ToListAsync();
        return roles;
    }

    //public async Task<RoleDto?> GetRoleByIdAsync(int roleId)
    //{
    //    RoleDto? role = await _db.Roles
    //        .Select(role => new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName })
    //        .FirstOrDefaultAsync();
    //    return role;
    //}

    public async Task<RoleDto?> GetRoleByIdAsync(int roleId)
    {
        RoleDto? adminRole = await (
            from role in _db.Roles
            where role.RoleId == roleId
            select new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName }
            ).FirstOrDefaultAsync();

        return adminRole;
    }
}