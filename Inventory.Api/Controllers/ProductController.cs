using Inventory.Application.Interfaces;
using Inventory.Application.Products.Commands;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inventory.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }
    /// <summary>
    /// Gets all products.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();

        return Ok(products);
    }
    /// <summary>
    /// Gets a product by its Id.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
            return NotFound();
        return Ok(product);
    }
    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="command">
    /// Name: Product name.
    /// Price: Product price.
    /// Stock: Initial stock.
    /// CategoryId: Category identifier.
    /// </param>
    [HttpPost]
    public async Task<IActionResult> Create(
    [FromBody] CreateProductCommand command)
    {
        var product = new Product
        {
            Name = command.Name,
            Price = command.Price,
            Stock = command.Stock,
            CategoryId = command.CategoryId
        };
        var id = await _productService.CreateAsync(product);
        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id });
    }
    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="command">
    /// Id: Product identifier.
    /// Name: Product name.
    /// Price: Product price.
    /// CategoryId: Category identifier.
    /// </param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
    int id,
    [FromBody] UpdateProductCommand command)
    {
        var product = new Product
        {
            Id = id,
            Name = command.Name,
            Price = command.Price,
            CategoryId = command.CategoryId
        };
        await _productService.UpdateAsync(product);
        return NoContent();
    }
    /// <summary>
    /// Deletes an existing product.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);
        return NoContent();
    }
    /// <summary>
    /// Activates a previously deleted product.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _productService.ActivateAsync(id);
        return NoContent();
    }
}