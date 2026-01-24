using ClinicaCitas.Data;
using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using Dapper;

namespace ClinicaCitas.Services;

public class PacienteService : IPacienteService
{
    private readonly IConexion _conexion;
    public readonly IPacienteData _pacienteData;

    public PacienteService(IConexion conexion, IPacienteData pacienteData)
    {
        _conexion = conexion;
        _pacienteData = pacienteData;
    }

    /// <summary>
    /// Registra una nueva cita para el paciente.
    /// Valida que el paciente no tenga conflicto de horario y asigna automáticamente un doctor disponible.
    /// </summary>
    /// <param name="paciente">Objeto que contiene los datos de la cita a registrar.</param>
    /// <param name="ct">Token de cancelación para la operación asincrónica.</param>
    /// <returns>Resultado que contiene un mensaje de éxito o error al registrar la cita.</returns>
    public async Task<Result<string>> RegisterAppointment(Paciente paciente, CancellationToken ct)
    {
        // Validar si ya tiene cita en esa fecha y hora
        var validationResult = await _pacienteData
            .ValidateIfUserHaveApoiment(paciente);

        if (!validationResult.IsSuccess)
            return Result<string>.Failure("Error validando la cita.");

        if (validationResult.Value)
            return Result<string>.Failure("Ya tienes una cita para esa fecha y hora.");

        // Obtener Id del doctor que lo va a atender
        var doctorId = await _pacienteData.GetAppoimentDoctor();

        // Insertar cita
        var insertResult = await _pacienteData
            .QueryInsertAppoimente(paciente, doctorId);

        if (!insertResult.IsSuccess || !insertResult.Value)
            return Result<string>.Failure("Error al generar tu cita.");

        return Result<string>.Success("Cita creada exitosamente.");
    }

    /// <summary>
    /// Reprograma una cita existente del paciente a una nueva fecha y hora.
    /// Valida que la cita original exista antes de proceder con la reprogramación.
    /// </summary>
    /// <param name="paciente">Objeto que contiene los datos de la cita a reprogramar.</param>
    /// <param name="ct">Token de cancelación para la operación asincrónica.</param>
    /// <returns>Resultado que contiene un mensaje de éxito o error al reprogramar la cita.</returns>
    public async Task<Result<string>> ReschenduleAppoiment(int citaId, Paciente paciente, CancellationToken ct)
    {
        // Validar si esa cita existe 
        var queryValidateExistAppoiment = await _pacienteData.ValidateIfExistAppoiment(citaId);
       
        if (!queryValidateExistAppoiment.IsSuccess)
            return Result<string>.Failure("No tienes citas agenadas para ese dia.");

        if(queryValidateExistAppoiment.Value)
        {
            var queryRescheduleAppoiment = await _pacienteData.RescheduleAppoiment(citaId, paciente);

            if (!queryRescheduleAppoiment.IsSuccess || !queryRescheduleAppoiment.Value)
                return Result<string>.Failure("Error al generar tu cita.");
        }

        return Result<string>.Success("Cita creada exitosamente.");
    }

    /// <summary>
    /// Cancela una cita existente del paciente.
    /// Valida que la cita exista antes de proceder con la cancelación.
    /// </summary>
    /// <param name="paciente">Objeto que contiene los datos de la cita a cancelar.</param>
    /// <param name="ct">Token de cancelación para la operación asincrónica.</param>
    /// <returns>Resultado que contiene un mensaje de éxito o error al cancelar la cita.</returns>
    public async Task<Result<string>> CancelAppoiment(int citaId, Paciente paciente, CancellationToken ct)
    {
        // Validar si esa cita existe 
        var queryValidateExistAppoiment = await _pacienteData.ValidateIfExistAppoiment(citaId);
       
        if (!queryValidateExistAppoiment.IsSuccess)
            return Result<string>.Failure("No tienes citas agenadas para ese dia.");
        
        if(queryValidateExistAppoiment.Value)
        {
            var queryCancelAppoiment = await _pacienteData.CancelAppoiment(citaId, paciente);

            if (!queryCancelAppoiment.IsSuccess || !queryCancelAppoiment.Value)
                return Result<string>.Failure("Error al generar tu cita.");
        }
        return Result<string>.Success("Cita cancelada exitosamente.");
    }
}