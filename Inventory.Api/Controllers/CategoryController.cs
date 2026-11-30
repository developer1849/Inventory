using Inventory.Application.Categories.Commands;
using Inventory.Application.Interfaces;
using Inventory.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Inventory.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }
    /// <summary>
    /// Gets all categories.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAllAsync();

        return Ok(categories);
    }
    /// <summary>
    /// Gets a category by its Id.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null)
            return NotFound();
        return Ok(category);
    }
    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="command">
    /// Name: Category name.
    /// </param>
    [HttpPost]
    public async Task<IActionResult> Create(
    [FromBody] CreateCategoryCommand command)
    {
        var category = new Category
        {
            Name = command.Name
        };
        var id = await _categoryService.CreateAsync(category);
        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new { id });
    }
    /// <summary>
    /// Updates an existing category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    /// <param name="command">
    /// Name: Category name.
    /// </param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateCategoryCommand command)
    {
        var category = new Category
        {
            Id = id,
            Name = command.Name
        };
        await _categoryService.UpdateAsync(category);
        return NoContent();
    }
    /// <summary>
    /// Deletes an existing category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return NoContent();
    }
    /// <summary>
    /// Activates a previously deleted category.
    /// </summary>
    /// <param name="id">Category identifier.</param>
    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id)
    {
        await _categoryService.ActivateAsync(id);
        return NoContent();
    }
}