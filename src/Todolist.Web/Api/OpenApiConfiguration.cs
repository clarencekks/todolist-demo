using Microsoft.OpenApi;

namespace Todolist.Web.Api;

public static class OpenApiConfiguration
{
    public static IServiceCollection AddTodoOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info = new OpenApiInfo
                {
                    Title = "Todolist Demo API",
                    Version = "1.0.0"
                };
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes =
                    new Dictionary<string, IOpenApiSecurityScheme>
                    {
                        ["Bearer"] = new OpenApiSecurityScheme
                        {
                            Type = SecuritySchemeType.Http,
                            Scheme = "bearer",
                            In = ParameterLocation.Header,
                            BearerFormat = "JWT"
                        }
                    };
                foreach (var operation in document.Paths.Values
                    .Where(path => path.Operations is not null)
                    .SelectMany(path => path.Operations!))
                {
                    operation.Value.Responses ??= new OpenApiResponses();
                    operation.Value.Responses["401"] = new OpenApiResponse
                    {
                        Description = "Missing, invalid, expired, or wrong-role Bearer token"
                    };
                    operation.Value.Security ??= [];
                    operation.Value.Security.Add(new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
                }

                return Task.CompletedTask;
            });
        });
        return services;
    }
}
