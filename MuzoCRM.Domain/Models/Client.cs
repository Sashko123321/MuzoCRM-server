using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;
public enum ClientStatus
{
    Thinking,
    Declined,
    Supported
}

public enum ClientType
{
    Individual,
    Company,
    PartnerCompany
}

public class Client: BaseModel
{
    public int Id { get; set; }
    public string Name { get; set; }

    public string? Description { get; set; }

    public ClientStatus Status { get; set; } = ClientStatus.Thinking;

    public ClientType Type { get; set; } = ClientType.Individual;

    public string? Email { get; set; }
    public string? Phone { get; set; }

    public ICollection<Cargo> Cargos { get; set; } = new List<Cargo>();
}