namespace ClinicaCitas.Models;

public class VerCitaAdministrador
{
    public int IdCita { get; set; }
    public string NombrePaciente { get; set;}
    public string ApellidoPaciente { get; set; }
    public string CorreoPaciente { get; set; }
    public DateTime FechaYHoraCita { get; set; }
    public string NombreDoctor { get; set; }
    public string ApellidoDoctor { get; set; }
    public string CorreoDoctor { get; set; }
}