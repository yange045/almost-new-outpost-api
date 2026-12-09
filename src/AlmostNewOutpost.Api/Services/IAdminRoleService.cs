using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface IAdminRoleService
{
    Task<List<RoleDto>> GetAllAsync();
    Task<RoleDto?> FindRoleByIdAsync(int roleId);
    Task<List<AdminUserDto>> GetRoleByIdAsync(int roleId);
}