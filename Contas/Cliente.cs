using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco
{
    public class Cliente
    {
        // Atributos
        private int id;
        private string nome;
        private string nif;
        private string username;
        private bool ativo;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public string Nif { get => nif; set => nif = value; }
        public string Username { get => username; set => username = value; }
        public bool Ativo { get => ativo; set => ativo = value; }

        // Construtor
        public Cliente(int id, string nome, string nif, string username, bool ativo)
        {
            Id = id;
            Nome = nome;
            Nif = nif;
            Username = username;
            Ativo = ativo;
        }
    }
}
