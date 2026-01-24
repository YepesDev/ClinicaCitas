using ClinicaCitas.Models;

namespace ClinicaCitas.Interfaces;
public interface IDoctorService
{
    Task<Result<List<VerCitas>>> GetAppoimtmentsByDoctorId(int doctorId);
    Task<Result<string>> EndAppointment(int citaId, string diagnosis);
}