
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MuzoCRM.Application.Services.Cargos;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/cargos")]
public class CargoController : ControllerBase
{
    
    private readonly CargosService _cargoService;

    public CargoController(CargosService cargoService)
    {
        _cargoService = cargoService;
    }

    [Authorize] 
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] CargoFilter filter, CancellationToken ct)
    {
        var result = await _cargoService.GetCargos(filter, ct);

        return Ok(result);
    }


    [Authorize] 
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var cargo = await _cargoService.GetCargoById(id, cancellationToken);
        if (cargo == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(cargo);
    }

    [Authorize] 
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CargoRequest request, CancellationToken cancellationToken)
    {
        var created = await _cargoService.AddCargo(request, cancellationToken);


        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);

    }

    [Authorize] 
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CargoRequest request, CancellationToken cancellationToken)
    {
        var updated = await _cargoService.UpdateCargo(id, request, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(updated);

    }

    [Authorize(Roles = "Admin")] 
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _cargoService.RemoveCargo(id, cancellationToken);
        if (deleted == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(deleted);
    }

    [Authorize(Roles = "Admin")] 
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive, CancellationToken cancellationToken)
    {
        var updated = await _cargoService.UpdateActivity(id, isActive, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(updated);

    }
}
