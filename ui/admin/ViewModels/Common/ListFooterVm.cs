namespace Admin.ViewModels.Common;

public sealed class ListFooterVm
{
    public string Prefix { get; set; } = string.Empty;
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int StartEntry { get; set; }
    public int EndEntry { get; set; }
    public int TotalCount { get; set; }
}
