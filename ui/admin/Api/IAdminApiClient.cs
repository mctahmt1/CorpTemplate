namespace Admin.Api;

public interface IAdminApiClient
{
    Task<ApiEnvelope<TResponse>> GetAsync<TResponse>(string relativePath, string? accessToken, CancellationToken cancellationToken);
    Task<ApiEnvelope<TResponse>> PostAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        string? accessToken,
        CancellationToken cancellationToken);
    Task<ApiEnvelope<TResponse>> PutAsync<TRequest, TResponse>(
        string relativePath,
        TRequest request,
        string? accessToken,
        CancellationToken cancellationToken);
    Task<ApiEnvelope<TResponse>> DeleteAsync<TResponse>(string relativePath, string? accessToken, CancellationToken cancellationToken);
}
