using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using Dapper;

namespace ClinicaCitas.Data;

public class DoctorData : IDoctorData
{
    private readonly IConexion _conexion;

    public DoctorData(IConexion conexion)
    {
        _conexion = conexion;
    }

    public async Task<Result<List<VerCitas>>> GetAppointmentsByDoctorId(int doctorId)
    {
        string query = @"
            SELECT
                c.id as IdCita,
                u.nombres as NombrePaciente,
                u.apellidos as ApellidoPaciente,
                u.correo as CorreoPaciente,
                c.fechayhora as FechaYHoraCita
            FROM citas c
            INNER JOIN usuarios u ON c.usuarioid = u.id AND u.rolid = 2
            INNER JOIN usuarios d ON c.doctorid = d.id AND d.rolid = 3 AND d.id = @doctorid
            WHERE c.estado = 'Agendada'
            WHERE c.doctorid = @doctorid
        ";

        var result = (await _conexion.ConexionPostgresSQL.QueryAsync<VerCitas>(query, new { doctorId })).ToList();

        if (result == null)
        {
            return Result<List<VerCitas>>.Failure("No se encontraron citas para el doctor especificado.");
        }

        return Result<List<VerCitas>>.Success(result);
    }

    public async Task<Result<string>> EndAppointment(int citaId, string diagnosis)
    {
        string updateQuery = @"
            UPDATE citas
            SET estado = 'Finalizada', diagnostico = @diagnosis
            WHERE id = @citaId
        ";

        int rowsAffected = await _conexion.ConexionPostgresSQL.ExecuteAsync(updateQuery, new { citaId, diagnosis });

        if (rowsAffected == 0)
        {
            return Result<string>.Failure("No se pudo finalizar la cita. Verifique el ID de la cita.");
        }

        return Result<string>.Success("Cita finalizada exitosamente.");
    }

    public async Task<Result<List<VerHistoriasClinicas>>> GetAllHealtyHistory()
    {
        string query = @"
            SELECT
                u.id as IdPaciente,
                u.nombres as NombrePaciente,
                u.apellidos as ApellidoPaciente,
                c.fechayhora as FechaYHoraCita
            FROM citas c
            INNER JOIN usuarios u ON c.usuarioid = u.id AND u.rolid = 2
            WHERE c.estado = 'Finalizada'
            ORDER BY u.id, c.fechayhora DESC
        ";

        var result = (await _conexion.ConexionPostgresSQL.QueryAsync<VerHistoriasClinicas>(query)).ToList();

        if (result == null)
        {
            return Result<List<VerHistoriasClinicas>>.Failure("No se encontraron historias clínicas.");
        }

        return Result<List<VerHistoriasClinicas>>.Success(result);
    }
}