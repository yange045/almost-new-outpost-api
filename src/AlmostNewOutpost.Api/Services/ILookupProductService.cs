using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services;

public interface ILookupProductService
{
    Task<LookupProductDto?> FindRoleByIdAsync(int productId);
}