using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly SuppliersService _suppliersService;

    public SuppliersController(SuppliersService suppliersService)
    {
        _suppliersService = suppliersService;
    }

    [HttpPost]
    public async Task<ActionResult<object>> Add([FromBody] SupplierCreateRequestDto request, CancellationToken cancellationToken)
    {
        var supplierId = await _suppliersService.AddAsync(request, cancellationToken);
        return Created(string.Empty, new { supplierId });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SupplierUpdateRequestDto request, CancellationToken cancellationToken)
    {
        var updated = await _suppliersService.UpdateAsync(id, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    // Link an existing set of products to a supplier by updating their SupplierId.
    [HttpPost("{id:int}/products/link")]
    public async Task<ActionResult<object>> LinkProducts(
        [FromRoute] int id,
        [FromBody] SupplierLinkProductsRequestDto request,
        CancellationToken cancellationToken)
    {
        var linkedCount = await _suppliersService.LinkProductsAsync(id, request, cancellationToken);
        return Ok(new { linkedCount });
    }
}

