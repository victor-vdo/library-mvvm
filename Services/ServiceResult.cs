namespace LibraryMvvm.Services;

public class ServiceResult
{
    public bool Success { get; }
    public string? Message { get; }

    private ServiceResult(bool success, string? message)
    {
        Success = success;
        Message = message;
    }

    public static ServiceResult Ok() => new(true, null);
    public static ServiceResult Fail(string message) => new(false, message);
}
