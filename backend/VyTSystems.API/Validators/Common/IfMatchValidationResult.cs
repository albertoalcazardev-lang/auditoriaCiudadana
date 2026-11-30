namespace VyTSystems.API.Validators.Common;

public sealed record IfMatchValidationResult(IfMatchHeaderStatus Status, string? Version);
