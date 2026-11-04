using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade
{
    public class Movimentacao
    {
        
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        
        public Movimentacao(string tipo, decimal valor)
        {
            Tipo = tipo;
            Valor = valor;
        }
        
    }
}
