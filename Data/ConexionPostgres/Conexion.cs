using ClinicaCitas.Data;
using Npgsql;

namespace ClinicaCitas.Data.ConexionPostgres;

public class Conexion : IConexion, IDisposable
{
    public NpgsqlConnection ConexionPostgresSQL {get;}

    public Conexion(string connectionString)
    {
        if(string.IsNullOrEmpty(connectionString))
            throw new ArgumentException(nameof(connectionString));

        ConexionPostgresSQL = new NpgsqlConnection(connectionString);
        ConexionPostgresSQL.Open();
       
    }

    public void Dispose()
    {
        ConexionPostgresSQL?.Close();
    }
}