using ClinicaCitas.Models;

namespace ClinicaCitas.Data;

public interface ILoginData
{
    Task<Result<LoginResult>> AuthenticationLogin(Login login, CancellationToken ct);
    Task<Result<LoginResultPass>> GetPassHashUser(string correo);
}