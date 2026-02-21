namespace Admin.Localization;

public interface IAdminUiLocalizationRuntimeProvider
{
    Task<AdminUiLocalizationRuntimeSettings> GetAsync(HttpContext context, CancellationToken cancellationToken = default);
}
