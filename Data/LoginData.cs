using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Models;
using Dapper;

namespace ClinicaCitas.Data;

public class LoginData : ILoginData
{
    private readonly IConexion _conexion;

    public LoginData(IConexion conexion)
    {
        _conexion = conexion;
    }

    // Metodo para saber si el usuario esta registrado 
    // Su salida es un string que dira si esta o no
    public async Task<Result<LoginResult>> AuthenticationLogin(Login login, CancellationToken ct)
    {
        var query =  @"
            SELECT  
                u.nombres as Nombres,  
                u.apellidos as Apellidos, 
                u.correo as Correo,
                r.rol as Rol
            FROM usuarios u
            INNER JOIN roles r ON u.rolid = r.id
            WHERE u.correo = @correo
        ";

        var usuario = await _conexion.ConexionPostgresSQL
        .QueryFirstOrDefaultAsync<LoginResult>(query, new
        {
            correo = login.Username,
            
        });

        if (usuario == null)
            return Result<LoginResult>.Failure("Usuario no esta registtrado");
        
        return Result<LoginResult>.Success(usuario);
    }

    public async Task<Result<LoginResultPass>> GetPassHashUser(string correo)
    {
        string query = @"
            SELECT  
                u.id,
                u.contrasena as Contrasena
            FROM usuarios u
            WHERE u.correo = @correo;
        ";

        var usuario = await _conexion.ConexionPostgresSQL
        .QueryFirstOrDefaultAsync<LoginResultPass>(query, new
        {
            correo = correo
            
        });

        if (usuario == null)
            return Result<LoginResultPass>.Failure("Usuario no esta registtrado");
        
        return Result<LoginResultPass>.Success(usuario);
    }
}