using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Services;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientController : ControllerBase
{
    private readonly ClientService _clientService;

    public ClientController(ClientService clientService)
    {
        _clientService = clientService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ClientFilter filter)
    {
        var result = await _clientService.GetClients(filter);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var client = await _clientService.GetClientById(id);
        if (client == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(client);
    }
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClientRequest request)
    {
        try
        {
            var created = await _clientService.AddClient(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException ex)
        {
            // Не 4xx/5xx, а інформаційна відповідь про дубль
            return Ok(new 
            { 
                duplicated = true, 
                message = "Клієнт з таким номером вже існує." 
            });
        }
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClientRequest request)
    {
        var updated = await _clientService.UpdateClient(id, request);
        if (updated == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _clientService.RemoveClient(id);
        if (deleted == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(deleted);
    }
}