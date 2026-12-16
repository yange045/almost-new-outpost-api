using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Repositories;

public interface ILookupProductRepository
{
    Task<LookupProductDto?> GetProductById(int productId);
}