using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace CorpTemplate.Api.Routing;

public sealed class ConditionalCultureControllerConvention : IApplicationModelConvention
{
    private readonly string[] _languageCodes;

    public ConditionalCultureControllerConvention(IEnumerable<string> languageCodes)
    {
        _languageCodes = languageCodes
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.ToLowerInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public void Apply(ApplicationModel application)
    {
        if (_languageCodes.Length == 0)
        {
            return;
        }

        var regexPattern = string.Join("|", _languageCodes.Select(code => $"^{Regex.Escape(code)}$"));
        var culturePrefix = new AttributeRouteModel(new RouteAttribute($"{{culture:regex({regexPattern})}}"));

        foreach (var controller in application.Controllers)
        {
            var selectorsWithRoute = controller.Selectors
                .Where(x => x.AttributeRouteModel is not null)
                .ToArray();

            foreach (var selector in selectorsWithRoute)
            {
                var prefixedRoute = AttributeRouteModel.CombineAttributeRouteModel(
                    culturePrefix,
                    selector.AttributeRouteModel);

                controller.Selectors.Add(new SelectorModel(selector)
                {
                    AttributeRouteModel = prefixedRoute
                });
            }
        }
    }
}
