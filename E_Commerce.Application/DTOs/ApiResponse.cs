namespace E_Commerce.Application.DTOs;

public class ApiResponse<T>
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public IReadOnlyList<string>? Errors { get; set; }

    public ApiResponse(int statusCode, string message, T? data = default, IReadOnlyList<string>? errors = null)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
        Errors = errors;
    }

    public static ApiResponse<T> Success(T data, string message = "Success", int statusCode = 200)
        => new(statusCode, message, data);

    public static ApiResponse<T> Fail(int statusCode, string message, IReadOnlyList<string>? errors = null)
        => new(statusCode, message, default, errors);
}
