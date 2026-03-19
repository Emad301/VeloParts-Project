using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // Create a new category (optionally under a parent).
    [HttpPost]
    public async Task<ActionResult<object>> Add(
        [FromBody] CategoryCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await _categoryService.AddAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, new { categoryId = id });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get flat list of all categories.
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        return Ok(categories);
    }

    // Get a single category by id.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);
        return category is null ? NotFound() : Ok(category);
    }

    // Get nested categories as a tree based on ParentCategoryId.
    [HttpGet("nested")]
    public async Task<ActionResult<List<CategoryNodeDto>>> GetNested(CancellationToken cancellationToken)
    {
        var tree = await _categoryService.GetNestedAsync(cancellationToken);
        return Ok(tree);
    }

    // Update a category (including moving it under a new parent).
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CategoryUpdateRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var updated = await _categoryService.UpdateAsync(id, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Delete a category. If it has children, deletion is blocked.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _categoryService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            // For example: cannot delete a category that has child categories.
            return BadRequest(new { message = ex.Message });
        }
    }
}

