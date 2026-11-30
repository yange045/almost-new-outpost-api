using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;

namespace AlmostNewOutpost.Api.Services;

public class RoleService : IRoleService
{
    private readonly IRoleAdminRepository _roles;

    public RoleService(IRoleAdminRepository roles)
    {
        _roles = roles;
    }

    public async Task<List<RoleDto>> GetAllAsync()
    {
        return await _roles.GetAllAsync();
    }
}