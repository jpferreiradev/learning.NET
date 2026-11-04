using System;
using System.Collections.Generic;
using System.Text;

namespace OrientacaoObjetos
{
    public class Aluno : Usuario // Exemplo de herança de classes
    {
        public int Matricula;
      
        public decimal Media {  get; private set; }
        private List<Materia> Materias;

        public Aluno() : base()
        {
            Materias = new List<Materia>();
        }
        public Aluno(string nome) : base(nome) // Aqui você está fazendo referencia a classe que você está ( Aluno)
        {
            
            
         }

        public void CalcularMedia(decimal nota1, decimal nota2, decimal nota3)
        {

            decimal total = nota1 + nota2 + nota3;
            Media = total / 3;
        }
        public string AdicionarMateria(Materia materia)
        {
            foreach (Materia mate in Materias)
            {
                if (mate.Nome == materia.Nome)
                {
                    return "Esta matéria já existe!";
                }

               }
            Materias.Add(materia);
            return "Materia adicionada com sucesso!";


        }

        public override void Logar()
        {
            Console.WriteLine("O aluno logou!");
        }

        }
    }

