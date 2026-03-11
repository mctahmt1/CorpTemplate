using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text;

namespace Admin.Infrastructure.AdminUi;

public static class AdminRazorPagesRouteConventions
{
    public static void AddAdminKebabRoutes(this PageConventionCollection conventions)
    {
        conventions.AddFolderRouteModelConvention("/", model =>
        {
            foreach (var selector in model.Selectors)
            {
                var routeModel = selector.AttributeRouteModel;
                if (routeModel is null)
                {
                    continue;
                }

                routeModel.Template = BuildAdminKebabRouteTemplate(routeModel.Template);
            }
        });
    }

    private static string BuildAdminKebabRouteTemplate(string? template)
    {
        var combined = (AttributeRouteModel.CombineTemplates("admin", template) ?? string.Empty).Trim('/');
        if (string.IsNullOrWhiteSpace(combined))
        {
            return "admin";
        }

        var segments = combined.Split('/', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment.StartsWith('{') && segment.EndsWith('}'))
            {
                continue;
            }

            segments[i] = ToKebabCase(segment);
        }

        return string.Join('/', segments);
    }

    private static string ToKebabCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length + 8);
        for (var i = 0; i < value.Length; i++)
        {
            var current = value[i];

            if (current is '-' or '_' or ' ')
            {
                if (builder.Length > 0 && builder[^1] != '-')
                {
                    builder.Append('-');
                }

                continue;
            }

            var isUpper = char.IsUpper(current);
            if (isUpper)
            {
                var hasPrevious = i > 0;
                var previous = hasPrevious ? value[i - 1] : '\0';
                var next = i + 1 < value.Length ? value[i + 1] : '\0';
                var shouldInsertDash = hasPrevious &&
                                       (char.IsLower(previous) ||
                                        char.IsDigit(previous) ||
                                        (char.IsUpper(previous) && char.IsLower(next)));

                if (shouldInsertDash && builder.Length > 0 && builder[^1] != '-')
                {
                    builder.Append('-');
                }

                builder.Append(char.ToLowerInvariant(current));
                continue;
            }

            builder.Append(char.ToLowerInvariant(current));
        }

        return builder.ToString().Trim('-');
    }
}
