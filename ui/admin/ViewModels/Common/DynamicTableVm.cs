namespace Admin.ViewModels.Common;

public sealed class DynamicTableVm
{
    public string Prefix { get; set; } = string.Empty;
    public IReadOnlyCollection<DynamicTableColumnVm> Columns { get; set; } = Array.Empty<DynamicTableColumnVm>();
    public IReadOnlyCollection<DynamicTableRowVm> Rows { get; set; } = Array.Empty<DynamicTableRowVm>();
    public string EmptyText { get; set; } = "Kayıt bulunamadı.";
    public bool ShowSelectColumn { get; set; } = true;
    public bool ShowActionsColumn { get; set; } = true;
    public string ActionsHeaderText { get; set; } = "İşlemler";
}

public sealed class DynamicTableColumnVm
{
    public string Key { get; set; } = string.Empty;
    public string Header { get; set; } = string.Empty;
    public string? WidthClass { get; set; }
    public bool Sortable { get; set; }
    public string? NextSortValue { get; set; }
    public bool IsActiveSort { get; set; }
    public bool IsActiveSortDesc { get; set; }
}

public sealed class DynamicTableRowVm
{
    public string Id { get; set; } = string.Empty;
    public IReadOnlyDictionary<string, string?> Cells { get; set; } = new Dictionary<string, string?>();
    public string? ActionsHtml { get; set; }
}
