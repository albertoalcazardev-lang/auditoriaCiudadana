using Microsoft.AspNetCore.Mvc;

namespace VyTSystems.API.Contracts.Solicitudes;

public sealed class ListarSolicitudesRequest
{
    [FromQuery(Name = "q")]
    public string? Q { get; init; }

    [FromQuery(Name = "ent_d")]
    public string? EntD { get; init; }

    [FromQuery(Name = "ent_h")]
    public string? EntH { get; init; }

    [FromQuery(Name = "ven_d")]
    public string? VenD { get; init; }

    [FromQuery(Name = "ven_h")]
    public string? VenH { get; init; }

    [FromQuery(Name = "dias")]
    public string? Dias { get; init; }

    [FromQuery(Name = "dias_min")]
    public string? DiasMin { get; init; }

    [FromQuery(Name = "dias_max")]
    public string? DiasMax { get; init; }

    [FromQuery(Name = "sort")]
    public string? Sort { get; init; }

    [FromQuery(Name = "dir")]
    public string? Dir { get; init; }

    [FromQuery(Name = "page")]
    public string? Page { get; init; }

    [FromQuery(Name = "size")]
    public string? Size { get; init; }
}
