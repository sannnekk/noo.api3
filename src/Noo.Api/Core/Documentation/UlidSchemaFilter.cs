using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Noo.Api.Core.Documentation;

public class UlidSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(Ulid) && schema is OpenApiSchema concrete)
        {
            concrete.Type = JsonSchemaType.String;
            concrete.Format = "ulid";
            concrete.Examples = [JsonValue.Create("01ARZ3NDEKTSV4RRFFQ69G5FAV")];
            concrete.Description = "Universally Unique Lexicographically Sortable Identifier (ULID).";
            concrete.Pattern = "^[0-7][0-9A-HJKMNP-TV-Z]{25}$";
            concrete.ExternalDocs = new OpenApiExternalDocs
            {
                Description = "ULID Specification",
                Url = new Uri("https://github.com/ulid/spec")
            };
        }
    }
}
