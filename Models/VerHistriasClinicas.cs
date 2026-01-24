namespace ClinicaCitas.Models;

public class VerHistoriasClinicas
{
    public int IdPaciente { get; set; }
    public string NombrePaciente { get; set; }
    public string ApellidoPaciente { get; set; }
    public DateTime FechaYHoraCita { get; set; }
    public string NombreCompleto => $"{NombrePaciente} {ApellidoPaciente}";
}