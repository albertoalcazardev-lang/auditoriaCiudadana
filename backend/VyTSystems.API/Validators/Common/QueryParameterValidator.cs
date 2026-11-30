using VyTSystems.Application.Common.Validation;

namespace VyTSystems.API.Validators.Common;

public sealed class QueryParameterValidator : IQueryParameterValidator
{
    public bool TryReadSingle(
        IQueryCollection queryCollection,
        string key,
        string? boundValue,
        out string? resolvedValue,
        out ValidationError? duplicateError,
        string? propertyNameOverride = null,
        string? duplicateMessageOverride = null)
    {
        duplicateError = null;

        if (!queryCollection.ContainsKey(key))
        {
            resolvedValue = boundValue;
            return true;
        }

        var rawValues = queryCollection[key];
        if (rawValues.Count > 1)
        {
            resolvedValue = null;
            duplicateError = new ValidationError(
                propertyNameOverride ?? key,
                duplicateMessageOverride ?? $"El parámetro '{key}' no puede enviarse múltiples veces.");
            return false;
        }

        resolvedValue = rawValues[0] ?? boundValue ?? string.Empty;
        return true;
    }

    public string? ReadSingleRecordingError(
        IQueryCollection queryCollection,
        string key,
        string? boundValue,
        List<ValidationError> errors,
        HashSet<string> duplicatedKeys,
        string? duplicateMessageOverride = null)
    {
        if (TryReadSingle(
                queryCollection,
                key,
                boundValue,
                out var resolvedValue,
                out var duplicateError,
                duplicateMessageOverride: duplicateMessageOverride))
        {
            return resolvedValue;
        }

        duplicatedKeys.Add(key);
        errors.Add(duplicateError!);
        return null;
    }
}
