using Microsoft.Extensions.Primitives;

namespace VyTSystems.API.Validators.Common;

public interface IIfMatchHeaderValidator
{
    IfMatchValidationResult Inspect(StringValues ifMatchHeaders);
}
