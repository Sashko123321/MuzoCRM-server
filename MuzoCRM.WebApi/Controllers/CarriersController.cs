using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Services;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/carriers")]

public class CarrierController : ControllerBase
{
    private readonly CarrierService _carrierService;

    public CarrierController(CarrierService carrierService)
    {
        _carrierService = carrierService;
    }


    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] CarrierFilter filter)
    {
        var result = await _carrierService.GetCarriers(filter);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var carrier = await _carrierService.GetCarrierById(id);
        if (carrier == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(carrier);
    }

    [Authorize(Roles="Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CarrierRequest request)
    {
        var created = await _carrierService.AddCarrier(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles="Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CarrierRequest request)
    {
        var updated = await _carrierService.UpdateCarrier(id, request);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(updated);
    }

    [Authorize(Roles="Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _carrierService.RemoveCarrier(id);
        if (deleted == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(deleted);
    }
    
    [Authorize(Roles="Admin")]
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive)
    {
        var updated = await _carrierService.UpdateActivity(id, isActive);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(updated);
    }
}