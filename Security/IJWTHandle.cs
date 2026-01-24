using ClinicaCitas.Models;

namespace ClinicaCitas.Security;

public interface IJWTHandle
{
    Task<string> CreateToken(LoginResult loginResult);
}