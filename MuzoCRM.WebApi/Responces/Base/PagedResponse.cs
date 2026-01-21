namespace MuzoCRM.WebApi.Responces.Base;

public class PagedResponse<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public long ElapsedMilliseconds { get; set; }
}