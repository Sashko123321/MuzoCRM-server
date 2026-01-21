using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Services;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/cargos")]
public class CargoController : ControllerBase
{
    private readonly CargoService _cargoService;

    public CargoController(CargoService cargoService)
    {
        _cargoService = cargoService;
    }

    // Отримати список вантажів з фільтром
    [Authorize] 
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] CargoFilter filter)
    {
        var result = await _cargoService.GetCargos(filter);
        return Ok(result);
    }

    // Отримати вантаж по ID
    [Authorize] 
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cargo = await _cargoService.GetCargoById(id);
        if (cargo == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(cargo);
    }

    // Додати новий вантаж  
    [Authorize] 
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CargoRequest request)
    {
        var created = await _cargoService.AddCargo(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Оновити вантаж
    [Authorize] 
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CargoRequest request)
    {
        var updated = await _cargoService.UpdateCargo(id, request);
        if (updated == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(updated);
    }

    // Видалити вантаж
    [Authorize(Roles = "Admin")] 
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _cargoService.RemoveCargo(id);
        if (deleted == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(deleted);
    }

    // PATCH для зміни стану активності
    [Authorize(Roles = "Admin")] 
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive)
    {
        var updated = await _cargoService.UpdateActivity(id, isActive);
        if (updated == null)
            return NotFound(new { message = $"Cargo with id {id} not found." });

        return Ok(updated);
    }
}
