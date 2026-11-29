using Microsoft.OpenApi;

namespace VyTSystems.API.Extensions;

internal static class OpenApiExtensions
{
    public static IServiceCollection AddSp1OpenApi(this IServiceCollection services) =>
        services.AddOpenApi(options =>
        {
            options.AddOperationTransformer((operation, context, _) =>
            {
                if (string.Equals(context.Description.RelativePath, "api/solicitudes", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(context.Description.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase))
                {
                    operation.Parameters ??= [];
                    var existente = operation.Parameters.FirstOrDefault(p =>
                        string.Equals(p.Name, "Idempotency-Key", StringComparison.OrdinalIgnoreCase) &&
                        p.In == ParameterLocation.Header);

                    if (existente is OpenApiParameter parametro)
                    {
                        parametro.Required = true;
                        parametro.Description = "Clave única de idempotencia generada por el cliente (^[A-Za-z0-9._:-]{1,100}$).";
                    }
                    else if (existente is null)
                    {
                        operation.Parameters.Add(new OpenApiParameter
                        {
                            Name = "Idempotency-Key",
                            In = ParameterLocation.Header,
                            Required = true,
                            Description = "Clave única de idempotencia generada por el cliente (^[A-Za-z0-9._:-]{1,100}$).",
                            Schema = new OpenApiSchema
                            {
                                Type = JsonSchemaType.String,
                                MaxLength = 100,
                                Pattern = "^[A-Za-z0-9._:-]{1,100}$"
                            }
                        });
                    }
                }

                if (string.Equals(context.Description.RelativePath, "api/solicitudes/{id}", StringComparison.OrdinalIgnoreCase) &&
                    (string.Equals(context.Description.HttpMethod, "PUT", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(context.Description.HttpMethod, "DELETE", StringComparison.OrdinalIgnoreCase)))
                {
                    operation.Parameters ??= [];
                    var existente = operation.Parameters.FirstOrDefault(p =>
                        string.Equals(p.Name, "If-Match", StringComparison.OrdinalIgnoreCase) &&
                        p.In == ParameterLocation.Header);

                    if (existente is OpenApiParameter parametro)
                    {
                        parametro.Required = true;
                        parametro.Description = "ETag fuerte vigente de la solicitud entre comillas dobles (RFC 9110).";
                    }
                    else if (existente is null)
                    {
                        operation.Parameters.Add(new OpenApiParameter
                        {
                            Name = "If-Match",
                            In = ParameterLocation.Header,
                            Required = true,
                            Description = "ETag fuerte vigente de la solicitud entre comillas dobles (RFC 9110).",
                            Schema = new OpenApiSchema
                            {
                                Type = JsonSchemaType.String,
                                Pattern = "^\"[\\x21\\x23-\\x7E]{1,128}\"$"
                            }
                        });
                    }
                }

                return Task.CompletedTask;
            });
        });
}
