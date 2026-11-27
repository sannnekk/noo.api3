using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using SystemTextJsonPatch;

namespace Noo.Api.Core.Documentation;

public class JsonPatchOperationFilter : IOperationFilter
{
    /// <summary>
    /// If the type of the request body is a JSON Patch document,
    /// this operation filter will add the necessary metadata
    /// to the OpenAPI operation to indicate that it supports JSON Patch.
    /// </summary>
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var patchParameter = context.MethodInfo
            .GetParameters()
            .FirstOrDefault(p => p.ParameterType.IsGenericType &&
                                 p.ParameterType.GetGenericTypeDefinition() == typeof(JsonPatchDocument<>));

        if (patchParameter != null)
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, IOpenApiMediaType>
                {
                    ["application/json-patch+json"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = JsonSchemaType.Array,
                            Items = new OpenApiSchema
                            {
                                Type = JsonSchemaType.Object,
                                Properties = new Dictionary<string, IOpenApiSchema>
                                {
                                    ["op"] = new OpenApiSchema { Type = JsonSchemaType.String },
                                    ["path"] = new OpenApiSchema { Type = JsonSchemaType.String },
                                    ["value"] = new OpenApiSchema { Type = JsonSchemaType.Object }
                                },
                                Required = new HashSet<string> { "op", "path" }
                            }
                        }
                    }
                }
            };
        }
    }
}
