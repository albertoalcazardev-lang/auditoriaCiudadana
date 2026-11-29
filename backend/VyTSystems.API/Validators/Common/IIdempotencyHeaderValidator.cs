using VyTSystems.Application.Common.Validation;

namespace VyTSystems.API.Validators.Common;

public interface IIdempotencyHeaderValidator
{
    bool TryResolveSingle(
        IHeaderDictionary headers,
        string? boundIdempotencyKey,
        out string? resolvedKey,
        out ValidationError? error);
}
