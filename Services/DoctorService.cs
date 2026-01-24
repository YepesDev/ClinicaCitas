using ClinicaCitas.Data;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;

namespace ClinicaCitas.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorData _doctorData;

    public DoctorService(IDoctorData doctorData)
    {
        _doctorData = doctorData;
    }

    /// <summary>
    /// Obtiene las citas agendadas para un doctor específico por su ID.
    /// </summary>
    /// <param name="doctorId">ID del doctor cuyas citas se desean obtener.</param>
    /// <returns>Resultado que contiene la lista de citas o un mensaje de error.</returns>
    public async Task<Result<List<VerCitas>>> GetAppoimtmentsByDoctorId(int doctorId)
    {
        var appointments = await _doctorData.GetAppointmentsByDoctorId(doctorId);

        return appointments;
    }

    /// <summary>
    /// Al marcar una cita como finalizada. Se creeara la historia clinica del paciente.Y la cita se actualizara 
    /// a estado 'Finalizada'.
    /// <param name="citaId">ID de la cita a finalizar.</param>
    /// <param name="diagnosis">Diagnóstico de la cita.</param>
    /// <returns>Resultado que contiene un mensaje de éxito o error al finalizar la cita.</returns>
    public async Task<Result<string>> EndAppointment(int citaId, string diagnosis)
    {
        var endAppointmentResult = await _doctorData.EndAppointment(citaId, diagnosis);

        return endAppointmentResult;
    }

    /// <summary>
    /// Obtiene las historias clinicas de todos lo pacientes
    /// </summary>
    /// <returns>Resultado que contiene la lista de historias clinicas o un mensaje de error.</returns>
    public async Task<Result<List<VerHistoriasClinicas>>> GetAllMedicalRecords()
    {
        var medicalRecords = await _doctorData.GetAllHealtyHistory();
        
        return medicalRecords;
    }
    
    
}