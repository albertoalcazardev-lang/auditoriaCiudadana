using System.Text.RegularExpressions;
using Microsoft.Extensions.Primitives;

namespace VyTSystems.API.Validators.Common;

public sealed partial class IfMatchHeaderValidator : IIfMatchHeaderValidator
{
    [GeneratedRegex(@"^""([\x21\x23-\x7E]{1,128})""$", RegexOptions.CultureInvariant)]
    private static partial Regex StrongETagRegex();

    public IfMatchValidationResult Inspect(StringValues ifMatchHeaders)
    {
        if (ifMatchHeaders.Count == 0)
        {
            return new IfMatchValidationResult(IfMatchHeaderStatus.Missing, null);
        }

        if (ifMatchHeaders.Count != 1)
        {
            return new IfMatchValidationResult(IfMatchHeaderStatus.Malformed, null);
        }

        var raw = ifMatchHeaders[0];
        if (string.IsNullOrWhiteSpace(raw))
        {
            return new IfMatchValidationResult(IfMatchHeaderStatus.Missing, null);
        }

        if (raw.Any(c => char.IsControl(c) && c != '\t'))
        {
            return new IfMatchValidationResult(IfMatchHeaderStatus.Malformed, null);
        }

        var match = StrongETagRegex().Match(raw.Trim(' ', '\t'));
        if (!match.Success)
        {
            return new IfMatchValidationResult(IfMatchHeaderStatus.Malformed, null);
        }

        var version = match.Groups[1].Value;
        return string.Equals(version, "*", StringComparison.Ordinal)
            ? new IfMatchValidationResult(IfMatchHeaderStatus.Malformed, null)
            : new IfMatchValidationResult(IfMatchHeaderStatus.Valid, version);
    }
}
