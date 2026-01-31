

using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MuzoCRM.Application.Services.Carriers;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/carriers")]
public class CarrierController : ControllerBase
{
    private readonly CarriersService _carriersService;

    public CarrierController(CarriersService carriersService)
    {
        _carriersService = carriersService;
    }
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] CarrierFilter filter, CancellationToken ct)
    {

        var result = await _carriersService.GetCarriers(filter, ct);

        return Ok(result);
    }


    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var carrier = await _carriersService.GetCarrierById(id, cancellationToken);
        if (carrier == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(carrier);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CarrierRequest request, CancellationToken cancellationToken)
    {
        var created = await _carriersService.AddCarrier(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }


    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CarrierRequest request, CancellationToken cancellationToken)
    {
        var updated = await _carriersService.UpdateCarrier(id, request, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });


        return Ok(updated);

    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _carriersService.RemoveCarrier(id, cancellationToken);
        if (deleted == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });


        return Ok(deleted);

    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] ToggleActivityRequest request, CancellationToken cancellationToken)
    {
        var updated = await _carriersService.UpdateActivity(id, request.IsActive, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });


        return Ok(updated);

    }
}

