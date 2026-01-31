using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Clients;

public class ClientRequest
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ClientStatus Status { get; set; } = ClientStatus.Thinking;
    public ClientType Type { get; set; } = ClientType.Individual;
    public string? Email { get; set; }
    public string? Phone { get; set; }
}