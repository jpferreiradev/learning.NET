using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Atividade
{
    internal class PessoaFisica : Cliente
    {

        public PessoaFisica(string codigo, string nome) : base(codigo, nome)        {
        }

        public override decimal DescontarTaxa(decimal valor)
        {
            return valor - 1;
        }

    }
}
