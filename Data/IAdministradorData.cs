using ClinicaCitas.Models;
using Microsoft.Extensions.Primitives;

namespace ClinicaCitas.Data;

public interface IAdministradorData
{
    Task<Result<string>> CreatedNewUser(Usuario usuario, CancellationToken ct);
    Task<Result<List<VerPaciente>>> GetPatients();
    Task<Result<List<VerCitaAdministrador>>> GetAllAppointments();
}