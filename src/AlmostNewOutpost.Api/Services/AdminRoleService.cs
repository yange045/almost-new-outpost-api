using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;

namespace AlmostNewOutpost.Api.Services;

public class AdminRoleService : IAdminRoleService
{
    private readonly IRoleAdminRepository _roles;

    public AdminRoleService(IRoleAdminRepository roles)
    {
        _roles = roles;
    }

    public async Task<List<RoleDto>> GetAllAsync()
    {
        return await _roles.GetAllAsync();
    }

    public async Task<RoleDto?> FindRoleByIdAsync(int roleId)
    {
        return await _roles.GetRoleByIdAsync(roleId);
    }

    public async Task<List<AdminUserDto>> GetRoleByIdAsync(int roleId)
    {
        return await _roles.GetRoleById(roleId);
    }
}