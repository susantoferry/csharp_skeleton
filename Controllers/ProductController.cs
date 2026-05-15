using Microsoft.AspNetCore.Mvc;

using AirTaskerClone_API.DTOs;
using AirTaskerClone_API.Services;

namespace AirTaskerClone_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }

    // GET: api/products
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllProductsAsync();

        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetProductByIdAsync(id);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // GET: api/products/search?keyword=shoes
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        var products = await _service.SearchProductAsync(keyword);

        return Ok(products);
    }

    // GET: api/products/by-category?categoryId=1
    [HttpGet("by-category")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ByCategory([FromQuery] int categoryId)
    {
        var products = await _service.GetByCategoryAsync(categoryId);

        return Ok(products);
    }

    // GET: api/products/low-stock?threshold=5
    [HttpGet("low-stock")]
    [ProducesResponseType(typeof(IEnumerable<ProductResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> LowStock([FromQuery] int threshold = 10)
    {
        var products = await _service.GetLowStockAsync(threshold);

        return Ok(products);
    }

    // GET: api/products/sales-report?topN=5
    [HttpGet("sales-report")]
    [ProducesResponseType(typeof(IEnumerable<ProductSalesReportDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SalesReport([FromQuery] int topN = 10)
    {
        var report = await _service.GetSalesReportAsync(topN);

        return Ok(report);
    }

    // POST: api/products
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var created = await _service.CreateProductAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.ProductId },
            created
        );
    }

    // PUT: api/products/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var updated = await _service.UpdateProductAsync(id, dto);

        if (updated is null)
            return NotFound();

        return Ok(updated);
    }

    // DELETE: api/products/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteProductAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    // POST: api/products/5/restock
    [HttpPost("{id:int}/restock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Restock(int id, [FromBody] RestockDto dto)
    {
        if (dto.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        await _service.RestockProductAsync(id, dto.Quantity);

        return NoContent();
    }
}