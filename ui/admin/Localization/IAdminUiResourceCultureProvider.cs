namespace Admin.Localization;

public interface IAdminUiResourceCultureProvider
{
    IReadOnlyCollection<string> GetAvailableCultures();
}
