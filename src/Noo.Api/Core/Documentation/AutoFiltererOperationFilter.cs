using System.Reflection;
using System.Text.Json.Nodes;
using AutoFilterer.Abstractions;
using AutoFilterer.Attributes;
using AutoFilterer.Types;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Noo.Api.Core.Documentation;

// Port of AutoFilterer.Swagger, which is incompatible with Microsoft.OpenApi v2
public class AutoFiltererOperationFilter : IOperationFilter
{
    private static readonly HashSet<string> _paginationProperties = typeof(PaginationFilterBase)
        .GetProperties()
        .Select(p => p.Name)
        .ToHashSet();

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Parameters is not { Count: > 0 } parameters)
        {
            return;
        }

        RemoveInnerPaginationParameters(parameters);

        foreach (var parameter in parameters)
        {
            var description = context.ApiDescription.ParameterDescriptions
                .FirstOrDefault(d => d.Name.Equals(parameter.Name, StringComparison.OrdinalIgnoreCase));
            var containerType = description?.ModelMetadata?.ContainerType;

            if (containerType == null
                || description!.Name != nameof(IOrderable.Sort)
                || !typeof(IOrderable).IsAssignableFrom(containerType)
                || parameter.Schema is not OpenApiSchema schema)
            {
                continue;
            }

            schema.Enum = GetSortValues(containerType).Select(v => (JsonNode)JsonValue.Create(v)!).ToList();
        }
    }

    private static void RemoveInnerPaginationParameters(IList<IOpenApiParameter> parameters)
    {
        for (var i = parameters.Count - 1; i >= 0; i--)
        {
            var name = parameters[i].Name ?? string.Empty;
            var dot = name.LastIndexOf('.');

            if (dot > 0 && _paginationProperties.Contains(name[(dot + 1)..], StringComparer.OrdinalIgnoreCase))
            {
                parameters.RemoveAt(i);
            }
        }
    }

    private static IEnumerable<string> GetSortValues(Type filterType)
    {
        var possibleSortings = filterType.GetCustomAttribute<PossibleSortingsAttribute>();

        if (possibleSortings != null)
        {
            return possibleSortings.PropertyNames;
        }

        return filterType.GetProperties()
            .Where(p => p.GetCustomAttribute<IgnoreFilterAttribute>() == null)
            .SelectMany(p => GetPropertySortValues(p, null))
            .Distinct();
    }

    private static IEnumerable<string> GetPropertySortValues(PropertyInfo property, string? prefix)
    {
        var compareTo = property.GetCustomAttribute<CompareToAttribute>();

        if (compareTo != null)
        {
            return compareTo.PropertyNames.Where(IsSortable).Select(n => Join(prefix, n));
        }

        if (typeof(IFilter).IsAssignableFrom(property.PropertyType))
        {
            return property.PropertyType.GetProperties()
                .Where(p => IsSortable(p.Name))
                .SelectMany(p => GetPropertySortValues(p, Join(prefix, property.Name)));
        }

        return IsSortable(property.Name) ? [Join(prefix, property.Name)] : [];
    }

    private static bool IsSortable(string propertyName) => !_paginationProperties.Contains(propertyName);

    private static string Join(string? prefix, string name) => prefix == null ? name : $"{prefix}.{name}";
}
