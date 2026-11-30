using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Repositories;

public interface IRoleAdminRepository
{
    Task<List<RoleDto>> GetAllAsync();
}