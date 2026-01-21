using System.ComponentModel.DataAnnotations.Schema;
using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;

public class OrderPayment : BaseModel
{
    public int Id { get; set; } 

    [ForeignKey(nameof(Order))]
    public int OrderId { get; set; }     
    public Order Order { get; set; } = null!;

    public decimal Percentage { get; set; } = 0; 

    public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

    
}