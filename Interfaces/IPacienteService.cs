using ClinicaCitas.Models;

namespace ClinicaCitas.Interfaces;

public interface IPacienteService
{
    Task<Result<string>> RegisterAppointment(Paciente paciente, CancellationToken ct);
    Task<Result<string>> ReschenduleAppoiment(int citaId, Paciente paciente, CancellationToken ct);
    Task<Result<string>> CancelAppoiment(int citaId, Paciente paciente, CancellationToken ct);
}