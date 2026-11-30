namespace VyTSystems.API.Contracts.Common;

public sealed record IdempotentCreationResponse<T>(T Body, bool IsReplay);
