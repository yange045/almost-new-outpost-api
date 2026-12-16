using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories;

public class LookupProductRepository : ILookupProductRepository
{
    private readonly OutpostDbContext _db;

    public LookupProductRepository(OutpostDbContext db)
    {
        _db = db;
    }

    //public async Task<LookupProductDto> GetProductById(int productId)
    //{
    //    LookupProductDto? products = await (
    //        from product in _db.Products
    //        where product.ProductId == productId
    //        select new LookupProductDto { ProductId = product.ProductId, Name = product.Name, CategoryName = product.CategoryName, PricesCredits = product.PriceCredits }
    //        ).FirstOrDefaultAsync();

    //    return products;
    //}

    public async Task<LookupProductDto?> GetProductById(int productId)
    {
        return await (
            from products in _db.Products
            join categories in _db.Categories on products.ProductId equals categories.CategoryId
            where products.ProductId == productId
            select new LookupProductDto
            {
                ProductId = products.ProductId,
                Name = products.Name,
                CategoryName = categories.CategoryName,
                PricesCredits = products.PriceCredits
            }).FirstOrDefaultAsync();
    }

    //public async Task<List<LookupProductDto>> GetProductById(int productId)
    //{
    //    List<AdminUserDto> product = await (
    //        from products in _db.Products
    //        join categories in _db.Categories on categories.categoryId equals products.ProductId
    //        where role.RoleId == roleId
    //        select new LoookupProductDto
    //        {
    //            Id = user.UserId,
    //            Username = user.Username,
    //            RoleId = role.RoleId,
    //            Role = role.RoleName,
    //        }).ToListAsync();

    //    return product;
    //}
}