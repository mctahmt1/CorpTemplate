namespace Admin.ViewModels.Users;

public sealed class DeleteSelectedUsersVm
{
    public IReadOnlyCollection<Guid>? Ids { get; set; }
}
