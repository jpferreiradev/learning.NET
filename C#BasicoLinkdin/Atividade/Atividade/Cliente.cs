using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade
{
    public class Cliente
    {

        // Aqui tem 4 propriedades
        public string codigo {  get; private set; }
        public string Nome {  get; private set; }
        public decimal Saldo { get; private set; }

        public List<Movimentacao> Movimentacoes { get ; set; }
       

        public Cliente() 
        {
            Movimentacoes = new List<Movimentacao>();
        }

        public Cliente(string codigo, string nome) : this() // O uso do this é a chamada para o construtor padrão;
        {
            Nome = nome;
            codigo = codigo;
         
        }

        public void RealizarSaque(decimal valor)
        {
            if(Saldo > valor)
            {
                decimal valorMenosTaxa = DescontarTaxa(valor);
                Saldo -= Saldo - valor;
                AdicionarMovimentacao("SAQUE", valorMenosTaxa);
                Console.WriteLine($"Saque realizado com sucesso. Saldo{Saldo}");
            }
            else
            {
                Console.WriteLine("Valor insuficiente...");
            }
        }

         public void RealizarDeposito(decimal valor)
        {
            if(valor >= 10)
            {
                decimal valorMenosTaxa = DescontarTaxa(valor);
                Saldo += Saldo - valor;
                AdicionarMovimentacao("DEPOSITO", valorMenosTaxa);
                Console.WriteLine($"Saque realizado com sucesso. Saldo{Saldo}");
            }
            else
            {
                Console.WriteLine("Valor deve ser igual ou maior que R$ 10,00");
            }
        }
        
        private void AdicionarMovimentacao(string tipo, decimal valor)
        {
            Movimentacoes.Add(new Movimentacao(tipo,DescontarTaxa(valor)));
        }

        public virtual decimal DescontarTaxa(decimal valor)
        {
            return valor;
        }
    }
}
