using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;

public class Order : BaseModel
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Percentage { get; set; }
    public CommissionFor CommissionFor { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public int CarrierId { get; set; }
    public Carrier Carrier { get; set; }

    public List<Cargo> Cargos { get; set; } = new();
    public OrderPayment Payment { get; set; } = null!;
    public Dictionary<Currency, decimal> TotalByCurrency => Cargos
        .GroupBy(c => c.Currency)
        .ToDictionary(g => g.Key, g => g.Sum(c => c.Price));
}
