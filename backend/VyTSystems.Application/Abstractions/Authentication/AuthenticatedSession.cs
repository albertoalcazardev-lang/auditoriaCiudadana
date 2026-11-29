namespace VyTSystems.Application.Abstractions.Authentication;

public sealed record AuthenticatedSession(string UserId, string UserName, string[] Roles);
