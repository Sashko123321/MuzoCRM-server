namespace MuzoCRM.Application.Services.Statistics;
public class OrderShortResponse
{
    public int Id { get; set; }
    public List<string> CargosDescription { get; set; }
    public string StatusOrder { get; set; }

    public DateTime CreatedAt { get; set; }
}
