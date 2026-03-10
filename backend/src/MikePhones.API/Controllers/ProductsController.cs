using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MikePhones.Application.Common;
using MikePhones.Application.DTOs.Products;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ProductDto>>> Search(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] string? sortBy,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var result = await productService.SearchAsync(new ProductFilterRequest
        {
            Search = search,
            CategoryId = categoryId,
            SortBy = sortBy ?? "popularity",
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken);

        return Ok(result);
    }

    [HttpGet("featured")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> Featured([FromQuery] int count = 8, CancellationToken cancellationToken = default)
    {
        var products = await productService.GetFeaturedAsync(count, cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Create([FromBody] UpsertProductRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await productService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertProductRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await productService.UpdateAsync(id, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await productService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:int}/ratings")]
    [AllowAnonymous]
    public async Task<IActionResult> AddRating(int id, [FromBody] AddProductRatingRequest request, CancellationToken cancellationToken)
    {
        var updated = await productService.AddRatingAsync(id, request, cancellationToken);
        return updated ? Ok() : NotFound();
    }
}
