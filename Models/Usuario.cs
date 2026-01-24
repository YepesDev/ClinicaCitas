namespace ClinicaCitas.Models;

public class Usuario
{
    public required string Nombres {get; set;}
    public required string Apellidos {get; set;}
    public required string Correo {get; set;}
    public required int Ciudad {get; set;}
    public required string Contrasena {get; set;}
    public required int RolId {get; set;}
}