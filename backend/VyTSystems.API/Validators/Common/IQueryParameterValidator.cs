using VyTSystems.Application.Common.Validation;

namespace VyTSystems.API.Validators.Common;

public interface IQueryParameterValidator
{
    bool TryReadSingle(
        IQueryCollection queryCollection,
        string key,
        string? boundValue,
        out string? resolvedValue,
        out ValidationError? duplicateError,
        string? propertyNameOverride = null,
        string? duplicateMessageOverride = null);

    string? ReadSingleRecordingError(
        IQueryCollection queryCollection,
        string key,
        string? boundValue,
        List<ValidationError> errors,
        HashSet<string> duplicatedKeys,
        string? duplicateMessageOverride = null);
}
