using Microsoft.AspNetCore.WebUtilities;
using Microsoft.OpenApi;
using Noo.Api.Core.Exceptions;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Noo.Api.Core.Documentation;

public class ProducesOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var attributes = context.MethodInfo
            .GetCustomAttributes(typeof(ProducesAttribute), false)
            .Cast<ProducesAttribute>();

        operation.Responses = new OpenApiResponses();

        foreach (var attr in attributes)
        {
            var schema = attr.ResponseType != null
                ? context.SchemaGenerator.GenerateSchema(attr.ResponseType, context.SchemaRepository)
                : null;

            AddResponse(operation.Responses, attr.Status, schema);

            var errorSchema = context.SchemaGenerator.GenerateSchema(typeof(SerializedNooException), context.SchemaRepository);

            // Add error responses from exception types
            foreach (var statusCode in attr.ExceptionCodes)
            {
                AddResponse(operation.Responses, statusCode, errorSchema);
            }
        }
    }

    private void AddResponse(OpenApiResponses responses, int statusCode, IOpenApiSchema? schema)
    {
        var statusCodeStr = statusCode.ToString();
        var response = new OpenApiResponse
        {
            Description = GetDescription(statusCode),
            Content = new Dictionary<string, IOpenApiMediaType>
            {
                ["application/json"] = new OpenApiMediaType
                {
                    Schema = schema
                }
            }
        };

        responses.TryAdd(statusCodeStr, response);
    }

    private string GetDescription(int statusCode)
    {
        return ReasonPhrases.GetReasonPhrase(statusCode);
    }
}
