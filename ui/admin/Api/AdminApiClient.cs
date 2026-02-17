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
                var envelope = JsonSerializer.Deserialize<ApiEnvelope<TResponse>>(content, JsonOptions);
                if (envelope is not null)
                {
                    return envelope;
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
}
