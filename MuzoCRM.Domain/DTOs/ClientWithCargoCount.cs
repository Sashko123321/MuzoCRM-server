using MuzoCRM.Domain.Models;

namespace MuzoCRM.Domain.DTOs;

public class ClientWithCargoCount
{
    public Client Client { get; set; } = null!;
    public int CargoCount { get; set; }
}