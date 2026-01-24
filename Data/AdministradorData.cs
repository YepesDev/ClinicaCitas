using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Models;
using Dapper;

namespace ClinicaCitas.Data;

public class AdministradorData : IAdministradorData
{
    private readonly IConexion _conexion;

    public AdministradorData(IConexion conexion)
    {
        _conexion = conexion;
    }
    
    public async Task<Result<string>> CreatedNewUser(Usuario usuario, CancellationToken ct)
    {
        string query = @"
            INSERT INTO usuarios 
                (nombres, apellidos, correo, ciudadid, contrasena, rolid) 
            VALUES
                (@nombres, @apellidos, @correo, @ciudadid, @contrasena, @rolid);
        ";

        var result = await _conexion.ConexionPostgresSQL.ExecuteAsync(query, new
        {
            nombres = usuario.Nombres,
            apellidos = usuario.Apellidos,
            correo = usuario.Correo,
            ciudadid = usuario.Ciudad,
            contrasena = usuario.Contrasena,
            rolid = usuario.RolId
        });

        if (result > 0)
            return Result<string>.Success("Usuario Creado con exito");
        
        return Result<string>.Failure("El usuario no se pudo registar");
    }

    public async Task<Result<List<VerPaciente>>> GetPatients()
    {
        string query = @" 
            SELECT
                u.id as Id,
                u.nombres as Nombres,
                u.apellidos as Apellidos,
                u.correo as Correo,
                r.rol as Rol,
                m.nombre as Municipio,
                d.nombre as Departamento,
                p.nombre as Pais
            FROM usuarios u
            INNER JOIN roles r ON r.id = u.rolid
            INNER JOIN municipios m ON m.id = u.ciudadid
            INNER JOIN departamentos d ON d.id = m.departamentoid
            INNER JOIN paises p ON p.id = d.paisid;
        ";

        var result = (await _conexion.ConexionPostgresSQL.QueryAsync<VerPaciente>(query)).ToList();

        if (result == null || !result.Any())
            return Result<List<VerPaciente>>.Failure("Error al obtener usuarios");

        return Result<List<VerPaciente>>.Success(result);
    }

    public async Task<Result<List<VerCitaAdministrador>>> GetAllAppointments()
    {
        string query = @"
            SELECT
                c.id as IdCita,
                u.nombres as NombrePaciente,
                u.apellidos as ApellidoPaciente,
                u.correo as CorreoPaciente,
                m.nombre as MedicoNombre,
                m.apellidos as MedicoApellido,
                c.fecha_hora as FechaHora,
                c.estado as Estado
            FROM citas c
            INNER JOIN usuarios u ON u.id = c.pacienteid
            INNER JOIN medicos m ON m.id = c.medicoid;
        ";

        var result = (await _conexion.ConexionPostgresSQL.QueryAsync<VerCitaAdministrador>(query)).ToList();

        if (result == null || !result.Any())
            return Result<List<VerCitaAdministrador>>.Failure("Error al obtener citas");

        return Result<List<VerCitaAdministrador>>.Success(result);
    }
}