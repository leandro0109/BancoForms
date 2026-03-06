using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco
{
    internal class Utilizador
    {
        private string nome;
        private string senha;
        private string nivel;

        public Utilizador(string nome, string senha, string nivel)
        {
            this.nome = nome;
            this.senha = senha;
            this.nivel = nivel;
        }

        public string Nome { get => nome; set => nome = value; }
        public string Senha { get => senha; set => senha = value; }
        public string Nivel { get => nivel; set => nivel = value; }
    }
}
