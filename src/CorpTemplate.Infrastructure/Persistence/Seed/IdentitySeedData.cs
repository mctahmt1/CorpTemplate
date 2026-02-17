using CorpTemplate.Domain.Authorization;

namespace CorpTemplate.Infrastructure.Persistence.Seed;

internal static class IdentitySeedData
{
    public static readonly Guid AdminRoleId = Guid.Parse("4f9f3974-8f4f-4e0a-a785-cf9d4548f730");
    public static readonly Guid UserRoleId = Guid.Parse("f15d04e6-5600-4f34-ae90-b935470f99fc");

    public static readonly Guid UsersReadPermissionId = Guid.Parse("1a721f1f-2477-40e6-a0f5-5502ea89d2e8");
    public static readonly Guid UsersCreatePermissionId = Guid.Parse("d51329a4-c80f-4ed3-a5f9-5923b90d4918");
    public static readonly Guid UsersUpdatePermissionId = Guid.Parse("0f253f6f-03ec-4b8c-bd3f-cbc1d39f4802");
    public static readonly Guid UsersDeletePermissionId = Guid.Parse("80355055-726a-49d5-9ad8-3bf6455db28e");
    public static readonly Guid SettingsUpdatePermissionId = Guid.Parse("2dcf885a-7d4b-433a-a45f-2436da6c2f8f");

    public static IReadOnlyCollection<(Guid Id, string Code, string Name)> Permissions =>
    [
        (UsersReadPermissionId, PermissionCodes.UsersRead, "Users Read"),
        (UsersCreatePermissionId, PermissionCodes.UsersCreate, "Users Create"),
        (UsersUpdatePermissionId, PermissionCodes.UsersUpdate, "Users Update"),
        (UsersDeletePermissionId, PermissionCodes.UsersDelete, "Users Delete"),
        (SettingsUpdatePermissionId, PermissionCodes.SettingsUpdate, "Settings Update")
    ];
}
