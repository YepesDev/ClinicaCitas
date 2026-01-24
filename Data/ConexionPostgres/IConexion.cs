using Npgsql;

namespace ClinicaCitas.Data.ConexionPostgres;

public interface  IConexion
{
    NpgsqlConnection ConexionPostgresSQL {get;}
}