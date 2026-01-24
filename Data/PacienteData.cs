using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Enums;
using ClinicaCitas.Models;
using Dapper;

namespace ClinicaCitas.Data;

public class PacienteData : IPacienteData
{
    private readonly IConexion _conexion;

    public PacienteData(IConexion conexion)
    {
        _conexion = conexion;
    }

    public async Task<Result<bool>> ValidateIfUserHaveApoiment(Paciente paciente)
    {
        var query = @"
            SELECT count(*) 
            FROM citas 
            WHERE usuarioid =  @usuarioid and fechayhora = @fechayhora
        ";

        int resultValidateAppoiment = await _conexion.ConexionPostgresSQL.QueryFirstOrDefaultAsync<int>(query, new
        {
            usuarioid = paciente.UsuarioId,
            fechayhora = paciente.FechaHora
        });

        return Result<bool>.Success(resultValidateAppoiment > 0);
    }

    public async Task<Result<bool>> QueryInsertAppoimente(Paciente paciente, int doctorId)
    {
        var query = @"
            INSERT INTO citas (usuarioid, fechayhora, estado, doctorId) 
            VALUES (@usuarioid, @fechayhora, @estado, @doctorId)
        ";
        int resultCreatedAppoiment = 
            await _conexion.ConexionPostgresSQL.ExecuteAsync(query, new
            {
                usuarioid = paciente.UsuarioId,
                fechayhora = paciente.FechaHora,
                estado = EstadoCita.Agendada.ToString(),
                doctorId = doctorId
            }
        );

        return Result<bool>.Success(resultCreatedAppoiment > 0);
    }

    public async Task<Result<bool>> ValidateIfExistAppoiment(int citaId)
    {
        var query = @"
            SELECT count(*) FROM citas WHERE id = @Id
        ";

        int resultValidateExistAppoiment = await _conexion.ConexionPostgresSQL.QueryFirstOrDefaultAsync<int>(query, new
        {
            id = citaId
        });

        return Result<bool>.Success(resultValidateExistAppoiment > 0);
    }
    
    public async Task<Result<bool>> RescheduleAppoiment(int citaId, Paciente paciente) 
    {
        var query = @"
            UPDATE citas 
            SET 
                fechayhora = @fechayhora,
                estado = @estado
            WHERE id = @id
        ";

        int resultRescheduleAppoiment = 
            await _conexion.ConexionPostgresSQL.ExecuteAsync(query, new
            {
                fechayhora = paciente.FechaHora,
                estado = EstadoCita.Reagendada.ToString(),
                id = citaId
            });

        return Result<bool>.Success(resultRescheduleAppoiment > 0);
    }

    public async Task<Result<bool>> CancelAppoiment(int citaId, Paciente paciente)
    {
        var query = @"
            UPDATE citas 
            SET 
                fechayhora = @fechayhora,
                estado = @estado
            WHERE id = @id
        ";

        int resultRescheduleAppoiment = 
            await _conexion.ConexionPostgresSQL.ExecuteAsync(query, new
            {
                fechayhora = paciente.FechaHora,
                estado = EstadoCita.Cancelada.ToString(),
                id = citaId
            });

        return Result<bool>.Success(resultRescheduleAppoiment > 0);
    }

    public async Task<int> GetAppoimentDoctor()
    {
        string query = @"SELECT u.id
            FROM usuarios u
            INNER JOIN roles r ON u.rolid = r.id
            LEFT JOIN citas c ON c.usuarioid = u.id
            WHERE r.rol = 'Doctor'
            GROUP BY u.id
            HAVING COUNT(c.id) < 10
            ORDER BY u.id
            LIMIT 1;
        ";

        var doctorId = await _conexion.ConexionPostgresSQL.QuerySingleAsync<int>(query);

        return doctorId;
    }
}