using System.Text.Json.Serialization;

namespace CorpTemplate.Application.Common.Responses;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyCollection<ApiError>? Errors { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; init; }

    public static ApiResponse<T> SuccessResponse(T? data, string message) => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResponse<T> ErrorResponse(string message, IReadOnlyCollection<ApiError>? errors, string? traceId) => new()
    {
        Success = false,
        Message = message,
        Errors = errors,
        TraceId = traceId
    };
}
