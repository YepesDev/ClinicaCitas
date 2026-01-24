using ClinicaCitas.Models;

namespace ClinicaCitas.Data;

public interface IPacienteData
{
    Task<Result<bool>> ValidateIfUserHaveApoiment(Paciente paciente);
    Task<Result<bool>> QueryInsertAppoimente(Paciente paciente, int doctorId);
    Task<Result<bool>> ValidateIfExistAppoiment(int citaId);
    Task<Result<bool>> RescheduleAppoiment(int citaId, Paciente paciente);
    Task<Result<bool>> CancelAppoiment(int citaId, Paciente paciente);
    Task<int> GetAppoimentDoctor();
}