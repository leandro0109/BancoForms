using EFA57_Banco.Util;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace EFA57_Banco.Dao
{
    internal class UtilizadorDao
    {
        // Atributos
        private SqlConnection conn;

        // Construtores
        public UtilizadorDao(SqlConnection conn)
        {
            this.conn = conn;
        }

        // Métodos
        public List<Utilizador> listaUtilizadores()
        {
            List<Utilizador> utilizadores = new List<Utilizador>();
            string sql = "SELECT nome, senha, nivel FROM utilizadores";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Utilizador u = new Utilizador(
                        reader["nome"].ToString(),
                        reader["senha"].ToString(),
                        reader["senha"].ToString()
                        );
                    utilizadores.Add(u);
                }
            }
            return utilizadores;
        }  

        public void adicionarUtilizador(Utilizador u)
        {
            string sql = "INSERT INTO utilizadores (nome, senha, nivel) VALUES (@Nome, @Senha, @NivelAcesso)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Nome", u.Nome);
                cmd.Parameters.AddWithValue("@Senha", u.Senha);
                cmd.Parameters.AddWithValue("@NivelAcesso", u.Nivel);

                cmd.ExecuteNonQuery();
            }
        }







    }
}
