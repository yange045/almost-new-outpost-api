using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;

namespace AlmostNewOutpost.Api.Services;

public class LookupProductService : ILookupProductService
{
    private readonly ILookupProductRepository _products;

    public LookupProductService(ILookupProductRepository products)
    {
        _products = products;
    }

    public async Task<LookupProductDto?> FindRoleByIdAsync(int productId)
    {
        return await _products.GetProductById(productId);
    }
}