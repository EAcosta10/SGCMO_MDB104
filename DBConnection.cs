using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace SGCMO_MDB104
{
    internal class DBConnection
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["SGCMO_DB"].ConnectionString;

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(connectionString);
        }
    }
}
