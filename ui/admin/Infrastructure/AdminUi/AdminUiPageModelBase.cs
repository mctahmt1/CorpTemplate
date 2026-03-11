using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Routing;

namespace Admin.Infrastructure.AdminUi;

public abstract class AdminUiPageModelBase : PageModel
{
    protected IActionResult RedirectToCurrentPagePreservingRouteAndQuery(params string[] excludedQueryKeys)
    {
        var excluded = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "handler"
        };

        foreach (var key in excludedQueryKeys)
        {
            if (!string.IsNullOrWhiteSpace(key))
            {
                excluded.Add(key);
            }
        }

        var routeValues = new RouteValueDictionary();

        foreach (var routeValue in RouteData.Values)
        {
            var key = routeValue.Key;
            if (string.Equals(key, "page", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(key, "handler", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            routeValues[key] = routeValue.Value;
        }

        foreach (var query in Request.Query)
        {
            if (excluded.Contains(query.Key))
            {
                continue;
            }

            if (query.Value.Count > 1)
            {
                routeValues[query.Key] = query.Value.ToArray();
                continue;
            }

            routeValues[query.Key] = query.Value.ToString();
        }

        return RedirectToPage(pageName: null, routeValues);
    }
}
