namespace Admin.Contracts.Users;

public sealed class UpdateAdminUserRequest
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string Role { get; set; } = string.Empty;
    public string? Password { get; set; }
}
