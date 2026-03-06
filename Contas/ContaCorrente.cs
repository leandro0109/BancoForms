using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFA57_Banco
{
    // Classe com herança
    internal class ContaCorrente : Conta
    {
        // Atributos
        private decimal limite;

        // Construtor
        public ContaCorrente(int idConta, decimal saldo, bool ativa, TipoConta tipo, Cliente cliente, decimal limite)
            : base(idConta, saldo, ativa, tipo, cliente)
        {
            this.limite = limite;
        }

        // Métodos 
        public override void mostrarDados()
        {
            base.mostrarDados();
            Console.WriteLine("Limite: " + limite);
        }

        public override void levantar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo + limite)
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

        public override void depositar(decimal valor)
        {
            base.depositar(valor);
            Op = TipoOperacao.Depósito;
            GerarInvoice();
        }

    }
}
