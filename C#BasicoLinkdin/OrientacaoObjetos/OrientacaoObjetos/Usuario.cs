using System;
using System.Collections.Generic;
using System.Text;

namespace OrientacaoObjetos
{
    public class Usuario
    {
        public string Email;
        public string Senha;
        public string Nome;


        public Usuario() {}

        public Usuario (string nome)
        {
            Nome = nome;
        }
        
        public virtual void Logar()
        {
            Console.WriteLine("O usuário logou...");
        }

    }
}
