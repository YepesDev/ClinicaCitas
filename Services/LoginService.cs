using ClinicaCitas.Data;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;
using ClinicaCitas.Security;
using Microsoft.AspNetCore.Mvc;
using Dapper;
using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Helpers;

namespace ClinicaCitas.Services;

public class LoginService : ILoginService
{
    private readonly ILogger<LoginService> _logger;
    private readonly ILoginData _loginData;
    private readonly IConexion _conexion;
    private readonly IJWTHandle _jWTHandle;

    public LoginService(ILogger<LoginService> logger, ILoginData loginData,
    IConexion conexion, IJWTHandle jWTHandle)
    {
        _logger = logger;
        _loginData = loginData;
        _conexion = conexion;
        _jWTHandle = jWTHandle;
    }

    /// <summary>
    /// Autentica un usuario mediante correo electrónico y contraseña.
    /// Valida las credenciales y genera un token JWT si son correctas.
    /// </summary>
    /// <param name="login">Objeto que contiene el correo (Username) y contraseña (Password) del usuario.</param>
    /// <param name="ct">Token de cancelación para la operación asincrónica.</param>
    /// <returns>Resultado que contiene el token JWT si la autenticación es exitosa, o un mensaje de error si falla.</returns>
    public async Task<Result<string>> LoginAuthentication(Login login, CancellationToken ct)
    {
        //obtener primero contrasena e Id segun el correo
        var passAndId = await _loginData.GetPassHashUser(login.Username);

        //Verificar Si la contrasena es correcta
        var validatePass = EncriptarContrasenas.VeryfiPassword(login.Password, passAndId.Value.Contrasena);

        if (validatePass)
        {
            var authentication = await _loginData.AuthenticationLogin(login, ct);
            var token = await _jWTHandle.CreateToken(authentication.Value);
            return Result<string>.Success(token);
        }
        
        return Result<string>.Failure("Los datos son incoorectos rectifica");
    }
}
