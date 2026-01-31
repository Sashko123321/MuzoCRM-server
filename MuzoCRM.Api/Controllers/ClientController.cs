
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Application.Services.Clients;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientController : ControllerBase
{
    private readonly ClientsService _clientService;

    public ClientController(ClientsService clientService)
    {
        _clientService = clientService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ClientFilter filter, CancellationToken cancellationToken)
    {
        var result = await _clientService.GetClients(filter, cancellationToken);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var client = await _clientService.GetClientById(id, cancellationToken);
        if (client == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(client);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClientRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var created = await _clientService.AddClient(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InvalidOperationException)
        {
            return Ok(new
            {
                duplicated = true,
                message = "Клієнт з таким номером вже існує."
            });
        }
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClientRequest request, CancellationToken cancellationToken)
    {
        var updated = await _clientService.UpdateClient(id, request, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _clientService.RemoveClient(id, cancellationToken);
        if (deleted == null)
            return NotFound(new { message = $"Client with id {id} not found." });

        return Ok(deleted);
    }
}
