using ClinicaCitas.Models;

namespace ClinicaCitas.Interfaces;

public interface IAdministradorService
{
    Task<Result<string>> CreatedNewUser(Usuario usuario, CancellationToken ct);
    Task<Result<List<VerPaciente>>> GetPatients();
    Task<Result<List<VerCitaAdministrador>>> GetAllAppointments();
    
}