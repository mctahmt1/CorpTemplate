using System.Text.Json.Serialization;

namespace Admin.Api;

public sealed class ApiEnvelope<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public T? Data { get; set; }

    public IReadOnlyCollection<ApiEnvelopeError>? Errors { get; set; }
    public string? TraceId { get; set; }
}

public sealed record ApiEnvelopeError(string Code, string Message, string? Field = null);
