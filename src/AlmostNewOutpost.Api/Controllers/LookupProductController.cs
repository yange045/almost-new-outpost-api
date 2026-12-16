using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Controllers;

[ApiController]
[Route("api/lookup/product")]
public class LookupProductController : ControllerBase
{
    private readonly ILookupProductService _productService;

    public LookupProductController(ILookupProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LookupProductDto>> GetByProductIdAsync([FromRoute] int id)
    {
        LookupProductDto? product = await _productService.FindRoleByIdAsync(id);

        if (product == null)
        {
            return Problem(title: "Product not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(product);
    }
}
