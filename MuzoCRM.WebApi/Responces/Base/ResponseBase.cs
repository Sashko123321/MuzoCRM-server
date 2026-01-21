namespace MuzoCRM.WebApi.Responces.Base;

public class ResponseBase<T> where T : class
{
    public ResponseBase(T? response, long elapsed)
    {
        Response = response;
        Elapsed = elapsed;
    }
    
    public T? Response { get; set; }
    public long Elapsed { get; set; }
}