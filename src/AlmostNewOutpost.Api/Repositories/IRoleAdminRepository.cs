using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Repositories;

public interface IRoleAdminRepository
{
    Task<List<RoleDto>> GetAllAsync();
    Task<RoleDto?> GetRoleByIdAsync(int roleId);
    Task<List<AdminUserDto>> GetRoleById(int roleId);
}