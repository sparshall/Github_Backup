namespace wdstuinforpttopfinthub.Models;

public interface IResponse { }

public interface IResponse<TValue> : IResponse
    
{
    public Exception? Error { get; }
    public bool Succeeded => Error is null;
    public bool Failed => !Succeeded;
    public TValue? Value { get; }
}
public class Response<TValue> : IResponse<TValue>
{
    public TValue? Value { get; protected set; }
    public Exception? Error { get; protected set; }
    protected Response(TValue? value = default, Exception? error = default)
    {
        Value = value;
        Error = error;
    }

    public static IResponse<TValue> Bad(Exception ex)
        => new Response<TValue>(default, ex);

    internal static IResponse<TValue> Ok(TValue item)
        => new Response<TValue>(item);
}
