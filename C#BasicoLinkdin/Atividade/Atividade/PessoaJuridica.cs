using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade
{
    public class PessoaJuridica : Cliente
    {
       
        public PessoaJuridica(string codigo, string nome) : base(codigo,nome)
        { }

        public override decimal DescontarTaxa(decimal valor)
        {
            return valor - 2;
        }

    }
}
