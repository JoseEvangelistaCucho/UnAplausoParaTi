using Oracle.ManagedDataAccess.Client;
using System.Data.SqlClient;

namespace UnAplausoParaTi.Application.DataBase
{
    public interface IConexionBD
    {
        OracleConnection ObtenerConexion();
        SqlConnection ObtenerConexionSQL();
    }
}
