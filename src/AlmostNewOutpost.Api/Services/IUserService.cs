using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface IUserService
{
    Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
    Task<AdminUserDto?> GetByIdAsync(int userId);
    Task<UserOperationStatus> ArchiveAsync(int userId);
    Task<UserOperationStatus> RestoreAsync(int userId);
}