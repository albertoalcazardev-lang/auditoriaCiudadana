namespace VyTSystems.API.Contracts.Common;

public sealed record VersionedResponse<T>(T Body, string ETag);
