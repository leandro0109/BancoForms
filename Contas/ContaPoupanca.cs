using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco
{
    // Classe com herança
    internal class ContaPoupanca : Conta
    {
        // Atributos
        private decimal taxa;

        // Construtor
        public ContaPoupanca(int idConta, decimal saldo, bool ativa, TipoConta tipo, Cliente cliente, decimal taxa)
            : base(idConta, saldo, ativa, tipo, cliente)
        {
            if(taxa < 0)
            {
                throw new ArgumentException("A taxa tem que ser positiva");
            }
            this.taxa = taxa;
        }

        // Métodos
        public override void depositar(decimal valor)
        {
            if (valor >= 0)
            {
                Saldo = base.Saldo + valor + (valor * (taxa / 100));
                Console.WriteLine("Depósito realizado com sucesso: " + (valor + (valor * (taxa / 100))) + "EUR");
                Op = TipoOperacao.Depósito;
                GerarInvoice();
            }
            else
            {
                Console.WriteLine("Valor a depositar tem que ser positivo");
            }
        }

        public override void levantar(decimal valor)
        {
            if (valor >= 0 && valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine("Levantamento realizado com sucesso: " + valor + "EUR");
                Op = TipoOperacao.Levantamento;
                GerarInvoice();
            }
            else
            {
                Console.WriteLine("Levantamento inválido");
            }
        }

        public override void mostrarDados()
        {
            base.mostrarDados();
        }

    }
}
