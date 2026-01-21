using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Responces;

public class ClientResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ClientStatus Status { get; set; }
    public ClientType Type { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int CargoCount { get; set; } // кількість вантажів
}