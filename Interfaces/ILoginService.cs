using ClinicaCitas.Models;

namespace ClinicaCitas.Interfaces;

public interface ILoginService
{
    Task<Result<string>> LoginAuthentication(Login login, CancellationToken ct);
}