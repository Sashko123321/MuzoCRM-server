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

    // Отримати список перевізників з фільтром
    [Authorize] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] CarrierFilter filter)
    {
        var result = await _carrierService.GetCarriers(filter);
        return Ok(result);
    }

    // Отримати одного перевізника по ID
    [Authorize] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var carrier = await _carrierService.GetCarrierById(id);
        if (carrier == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(carrier);
    }

    // Додати нового перевізника
    [Authorize(Roles="Admin")] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CarrierRequest request)
    {
        var created = await _carrierService.AddCarrier(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Оновити перевізника
    [Authorize(Roles="Admin")] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CarrierRequest request)
    {
        var updated = await _carrierService.UpdateCarrier(id, request);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(updated);
    }

    // Видалити перевізника
    [Authorize(Roles="Admin")] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _carrierService.RemoveCarrier(id);
        if (deleted == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(deleted);
    }
    
    // PATCH для зміни стану активності
    [Authorize(Roles="Admin")] // ✅ Тільки авторизовані користувачі можуть доступ
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive)
    {
        var updated = await _carrierService.UpdateActivity(id, isActive);
        if (updated == null)
            return NotFound(new { message = $"Carrier with id {id} not found." });

        return Ok(updated);
    }
}