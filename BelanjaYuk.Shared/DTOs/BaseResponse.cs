namespace BelanjaYuk.Shared.DTOs;

/// <summary>
/// Base response DTO for API responses
/// </summary>
public class BaseResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();
}

/// <summary>
/// Simple response without data
/// </summary>
public class BaseResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();
}

