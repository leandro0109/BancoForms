using EFA57_Banco.Dao;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco.Service
{
    internal class UtilizadorService
    {
        // Atributos
        private UtilizadorDao dao;

        // Construtores
        public UtilizadorService(SqlConnection conn)
        {
            dao = new UtilizadorDao(conn);
        }

        // Métodos
        public List<Utilizador> listaUtilizadores()
        {
            try
            {
                return dao.listaUtilizadores();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter lista de utilizadores: " + ex.Message);
            }
        }

        public static string gerarHash(string senha)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha.Trim())); 

                StringBuilder hex = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    hex.Append(hash[i].ToString("x2"));
                }
                return hex.ToString();
            }
        }

        public void adicionarUtilizador(Utilizador u)
        {
            try
            {
                dao.adicionarUtilizador(u);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao adicionar utilizador: " + ex.Message);
            }
        }





    }
}
