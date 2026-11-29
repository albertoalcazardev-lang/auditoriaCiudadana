namespace VyTSystems.Application.Abstractions.Authentication;

public interface IAuthenticatedSessionService
{
    AuthenticatedSession? GetCurrentSession();
    Task SignOutAsync();
}
