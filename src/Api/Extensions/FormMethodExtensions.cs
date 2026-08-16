using Microsoft.OpenApi.Models;

namespace RequestApproval.Api.Extensions;

internal static class FormMethodExtensions
{
    public static TBuilder WithFormOptionsOpenApi<TBuilder>(
        this TBuilder builder)
        where TBuilder : IEndpointConventionBuilder
    {
        builder.WithOpenApi(operation =>
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new()
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object"
                        }
                    }
                }
            };

            return operation;
        });
        return builder;
    }
}