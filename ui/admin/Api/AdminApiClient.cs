using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Admin.Configuration;
using Microsoft.Extensions.Options;

namespace Admin.Api;

public sealed class AdminApiClient : IAdminApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly AdminApiOptions _options;

    public AdminApiClient(HttpClient httpClient, IOptions<AdminApiOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public Task<ApiEnvelope<TResponse>> GetAsync<TResponse>(
        string relativePath,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var request = CreateRequest(HttpMethod.Get, relativePath, accessToken);
        return SendAsync<TResponse>(request, cancellationToken);
    }

    public Task<ApiEnvelope<TResponse>> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var message = CreateRequest(HttpMethod.Post, relativePath, accessToken);
        message.Content = CreateJsonContent(request);
        return SendAsync<TResponse>(message, cancellationToken);
    }

    public Task<ApiEnvelope<TResponse>> PutAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var message = CreateRequest(HttpMethod.Put, relativePath, accessToken);
        message.Content = CreateJsonContent(request);
        return SendAsync<TResponse>(message, cancellationToken);
    }

    public Task<ApiEnvelope<TResponse>> DeleteAsync<TResponse>(
        string relativePath,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        var request = CreateRequest(HttpMethod.Delete, relativePath, accessToken);
        return SendAsync<TResponse>(request, cancellationToken);
    }

    private static StringContent CreateJsonContent<TRequest>(TRequest request)
    {
        var json = JsonSerializer.Serialize(request, JsonOptions);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string relativePath, string? accessToken)
    {
        var uri = BuildUri(relativePath);
        var request = new HttpRequestMessage(method, uri);
        request.Headers.TryAddWithoutValidation("X-Client-App", "admin");

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return request;
    }

    private Uri BuildUri(string relativePath)
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/');
        var basePath = _options.BasePath.Trim();
        if (string.IsNullOrWhiteSpace(basePath))
        {
            basePath = "/api";
        }

        if (!basePath.StartsWith('/'))
        {
            basePath = "/" + basePath;
        }

        var normalizedRelativePath = relativePath.StartsWith('/')
            ? relativePath
            : "/" + relativePath;

        return new Uri($"{baseUrl}{basePath}{normalizedRelativePath}");
    }

    private async Task<ApiEnvelope<TResponse>> SendAsync<TResponse>(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    var envelope = JsonSerializer.Deserialize<ApiEnvelope<TResponse>>(content, JsonOptions);
                    if (envelope is not null)
                    {
                        return envelope;
                    }
                }
                catch (JsonException)
                {
                    return ParseNonEnvelopeResponse<TResponse>(content, response.IsSuccessStatusCode, response.ReasonPhrase);
                }
            }

            return new ApiEnvelope<TResponse>
            {
                Success = response.IsSuccessStatusCode,
                Message = response.ReasonPhrase ?? "Unexpected API response."
            };
        }
        catch (Exception exception)
        {
            return new ApiEnvelope<TResponse>
            {
                Success = false,
                Message = "API baglantisi sirasinda hata olustu.",
                Errors = [new ApiEnvelopeError("HttpClient", exception.Message)]
            };
        }
    }

    private static ApiEnvelope<TResponse> ParseNonEnvelopeResponse<TResponse>(string content, bool success, string? fallbackMessage)
    {
        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            var message =
                TryGetString(root, "message")
                ?? TryGetString(root, "title")
                ?? fallbackMessage
                ?? "Beklenmeyen API yanıtı.";

            var errors = ParseErrors(root);

            return new ApiEnvelope<TResponse>
            {
                Success = success,
                Message = message,
                Errors = errors.Count == 0 ? null : errors
            };
        }
        catch (JsonException)
        {
            return new ApiEnvelope<TResponse>
            {
                Success = success,
                Message = fallbackMessage ?? "Beklenmeyen API yanıtı."
            };
        }
    }

    private static List<ApiEnvelopeError> ParseErrors(JsonElement root)
    {
        var errors = new List<ApiEnvelopeError>();

        if (!TryGetPropertyIgnoreCase(root, "errors", out var errorsNode))
        {
            return errors;
        }

        if (errorsNode.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in errorsNode.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.Object)
                {
                    var code = TryGetString(item, "code") ?? "Validation";
                    var message = TryGetString(item, "message") ?? "Doğrulama hatası.";
                    var field = TryGetString(item, "field");
                    errors.Add(new ApiEnvelopeError(code, message, field));
                    continue;
                }

                if (item.ValueKind == JsonValueKind.String)
                {
                    errors.Add(new ApiEnvelopeError("Validation", item.GetString() ?? "Doğrulama hatası."));
                }
            }

            return errors;
        }

        if (errorsNode.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in errorsNode.EnumerateObject())
            {
                if (property.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var messageNode in property.Value.EnumerateArray())
                    {
                        if (messageNode.ValueKind == JsonValueKind.String)
                        {
                            errors.Add(new ApiEnvelopeError("Validation", messageNode.GetString() ?? "Doğrulama hatası.", property.Name));
                        }
                    }

                    continue;
                }

                if (property.Value.ValueKind == JsonValueKind.String)
                {
                    errors.Add(new ApiEnvelopeError("Validation", property.Value.GetString() ?? "Doğrulama hatası.", property.Name));
                }
            }
        }

        return errors;
    }

    private static string? TryGetString(JsonElement element, string propertyName)
    {
        if (!TryGetPropertyIgnoreCase(element, propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    private static bool TryGetPropertyIgnoreCase(JsonElement element, string propertyName, out JsonElement value)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (property.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }

        value = default;
        return false;
    }
}
