using System;
using System.Collections.Generic;
using System.Text;

namespace _17Indexers
{
    public  class Time
    {

        // definir limite array 
        string[] valor = new string[10];

        public string this[int i]
        {
            get
            {
                if(i >= 0 && i < valor.Length)
                {
                    // retornar o valor
                    return valor[i];
                }
                return "Erro";
                
            }

            set
            {
            if ( i >= 0 && i < valor.Length)
                {
                    // atribuir o valor
                    valor[i] = value; // representar o valor que eu estou atribuindo usando o indice de i
                }
            }
        }
     
    }
}
