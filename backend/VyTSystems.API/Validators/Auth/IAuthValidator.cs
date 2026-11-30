using VyTSystems.API.Contracts.Auth;
using VyTSystems.Application.Auth.CerrarSesion;
using VyTSystems.Application.Auth.Login;
using VyTSystems.Application.Auth.ObtenerSesion;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Validators.Auth;

public interface IAuthValidator
{
    Result<LoginCommand> ValidarLogin(LoginRequest? request);

    Result<ObtenerSesionQuery> ValidarObtenerSesion();

    Result<CerrarSesionCommand> ValidarCerrarSesion();
}
