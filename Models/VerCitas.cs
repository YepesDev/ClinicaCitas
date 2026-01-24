namespace ClinicaCitas.Models;

public class VerCitas
{
    public int Id {get; set;}
    public string Nombre {get; set;}
    public string Apellidos {get; set;}
    public List<Paciente> Pacientes {get; set;}
}