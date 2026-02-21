namespace Admin.ViewModels.Common;

public sealed class ListToolbarVm
{
    public string Prefix { get; set; } = string.Empty;
    public int PageSize { get; set; }
    public IReadOnlyCollection<int> PageSizeOptions { get; set; } = Array.Empty<int>();
    public string? Search { get; set; }
    public string SearchPlaceholder { get; set; } = "Ara";
    public string EntriesLabel { get; set; } = "kayıt";
    public string BulkDeleteButtonText { get; set; } = "Seçilenleri Sil";
}
