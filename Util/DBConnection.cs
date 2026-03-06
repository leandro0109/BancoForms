using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco.Util
{
    public class DBConnection
    {
        private const string URL = "Server=192.168.1.72,1433;Database=Banco;User Id=sa;Password=1234;TrustServerCertificate=True;";

        public static SqlConnection getConnection()
        {
            try
            {
                SqlConnection conn = new SqlConnection(URL);
                conn.Open();
                return conn;
            } finally {
                Console.WriteLine("Conexão estabelecida");
            }
        }
    }
}
