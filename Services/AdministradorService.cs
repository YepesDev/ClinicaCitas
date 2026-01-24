using ClinicaCitas.Data;
using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Helpers;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Models;

namespace ClinicaCitas.Services;

public class AdministradorService : IAdministradorService
{
    private readonly IAdministradorData _administradorData;

    public AdministradorService(IAdministradorData administradorData)
    {
        _administradorData = administradorData;
    }

    /// <summary>
    /// Crea un nuevo usuario en el sistema con la contraseña encriptada.
    /// </summary>
    /// <param name="usuario">Objeto usuario con los datos del nuevo usuario a crear.</param>
    /// <param name="ct">Token de cancelación para la operación asincrónica.</param>
    /// <returns>Resultado que contiene un mensaje de éxito o error de la creación del usuario.</returns>
    public async Task<Result<string>> CreatedNewUser(Usuario usuario, CancellationToken ct)
    {
        usuario.Contrasena = EncriptarContrasenas.Encrypt(usuario.Contrasena);

        var insertUser = await _administradorData.CreatedNewUser(usuario, ct);

        return insertUser;
    }

    /// <summary>
    /// Obtiene la lista de todos los pacientes registrados en el sistema.
    /// </summary>
    /// <returns>Resultado que contiene la lista de pacientes o un mensaje de error.</returns>
    public async Task<Result<List<VerPaciente>>> GetPatients()
    {
        var patients = await _administradorData.GetPatients();

        return patients;
    }

    /// <summary>
    /// Obtiene la lista de todas las citas agendadas en el sistema con información del paciente y doctor.
    /// </summary>
    /// <returns>Resultado que contiene la lista de citas o un mensaje de error.</returns>
    public async Task<Result<List<VerCitaAdministrador>>> GetAllAppointments()
    {
        var appointments = await _administradorData.GetAllAppointments();

        return appointments;
    }
}
