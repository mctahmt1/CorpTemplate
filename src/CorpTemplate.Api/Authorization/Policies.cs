using CorpTemplate.Domain.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace CorpTemplate.Api.Authorization;

public static class Policies
{
    public const string UsersRead = "Users.Read";
    public const string UsersCreate = "Users.Create";
    public const string UsersUpdate = "Users.Update";
    public const string UsersDelete = "Users.Delete";
    public const string SettingsUpdate = "Settings.Update";
}

public static class PermissionPolicyExtensions
{
    public static void AddPermissionPolicies(this AuthorizationOptions options)
    {
        options.AddPolicy(Policies.UsersRead, policy =>
            policy.RequireClaim("permission", PermissionCodes.UsersRead));

        options.AddPolicy(Policies.UsersCreate, policy =>
            policy.RequireClaim("permission", PermissionCodes.UsersCreate));

        options.AddPolicy(Policies.UsersUpdate, policy =>
            policy.RequireClaim("permission", PermissionCodes.UsersUpdate));

        options.AddPolicy(Policies.UsersDelete, policy =>
            policy.RequireClaim("permission", PermissionCodes.UsersDelete));

        options.AddPolicy(Policies.SettingsUpdate, policy =>
            policy.RequireClaim("permission", PermissionCodes.SettingsUpdate));
    }
}
