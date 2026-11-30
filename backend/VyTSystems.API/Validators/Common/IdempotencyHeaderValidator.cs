using VyTSystems.Application.Common.Validation;
using VyTSystems.Application.Solicitudes.Crear;

namespace VyTSystems.API.Validators.Common;

public sealed class IdempotencyHeaderValidator : IIdempotencyHeaderValidator
{
    private const string HeaderName = "Idempotency-Key";

    public bool TryResolveSingle(
        IHeaderDictionary headers,
        string? boundIdempotencyKey,
        out string? resolvedKey,
        out ValidationError? error)
    {
        resolvedKey = boundIdempotencyKey;
        error = null;

        if (!headers.TryGetValue(HeaderName, out var headerValues))
        {
            return true;
        }

        if (headerValues.Count > 1)
        {
            resolvedKey = null;
            error = new ValidationError(
                nameof(CrearSolicitudCommand.IdempotencyKey),
                "El encabezado Idempotency-Key no puede enviarse múltiples veces.");
            return false;
        }

        if (headerValues.Count == 1)
        {
            resolvedKey = headerValues[0];
        }

        return true;
    }
}
