using ClinicaCitas.Models;

namespace ClinicaCitas.Data;

public interface IDoctorData
{
    Task<Result<List<VerCitas>>> GetAppointmentsByDoctorId(int doctorId);
    Task<Result<string>> EndAppointment(int citaId, string diagnosis);
    Task<Result<List<VerHistoriasClinicas>>> GetAllHealtyHistory();
}