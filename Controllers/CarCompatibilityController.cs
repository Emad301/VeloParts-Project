using Microsoft.AspNetCore.Mvc;
using VeloParts.DTOs;
using VeloParts.Services;

namespace VeloParts.Controllers;

[ApiController]
[Route("api")]
public class CarCompatibilityController : ControllerBase
{
    private readonly CarCompatibilityService _service;

    public CarCompatibilityController(CarCompatibilityService service)
    {
        _service = service;
    }

    // Add a car brand.
    [HttpPost("carbrands")]
    public async Task<ActionResult<object>> AddBrand(
        [FromBody] CarBrandCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var brandId = await _service.AddBrandAsync(request, cancellationToken);
        return Created(string.Empty, new { brandId });
    }

    // Add a car model (creates an Engine record inline).
    [HttpPost("carmodels")]
    public async Task<ActionResult<object>> AddModel(
        [FromBody] CarModelCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var modelId = await _service.AddModelAsync(request, cancellationToken);
        return Created(string.Empty, new { modelId });
    }

    // Link a product to a specific car model.
    [HttpPost("carmodels/{modelId:int}/compatible-parts")]
    public async Task<ActionResult<object>> LinkCompatiblePart(
        [FromRoute] int modelId,
        [FromBody] CarPartCompatibilityCreateRequestDto request,
        CancellationToken cancellationToken)
    {
        var compatibilityId = await _service.LinkProductToModelAsync(modelId, request, cancellationToken);
        return Ok(new { compatibilityId });
    }

    // Show compatible parts for a given car model.
    [HttpGet("carmodels/{modelId:int}/compatible-parts")]
    public async Task<ActionResult<List<CompatiblePartDto>>> GetCompatibleParts(
        [FromRoute] int modelId,
        CancellationToken cancellationToken)
    {
        var parts = await _service.GetCompatiblePartsAsync(modelId, cancellationToken);
        return Ok(parts);
    }

    // List car brands (for frontend carousel).
    [HttpGet("carbrands")]
    public async Task<ActionResult<List<CarBrandDto>>> GetCarBrands(CancellationToken cancellationToken)
    {
        var brands = await _service.GetCarBrandsAsync(cancellationToken);
        return Ok(brands);
    }

    // List car models for a specific brand.
    [HttpGet("carbrands/{brandId:int}/carmodels")]
    public async Task<ActionResult<List<CarModelDto>>> GetCarModelsByBrand(
        [FromRoute] int brandId,
        CancellationToken cancellationToken)
    {
        var models = await _service.GetCarModelsByBrandAsync(brandId, cancellationToken);
        return Ok(models);
    }
}

