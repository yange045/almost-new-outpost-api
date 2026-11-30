using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
}