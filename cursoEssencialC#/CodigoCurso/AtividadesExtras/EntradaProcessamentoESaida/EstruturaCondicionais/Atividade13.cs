using System.ComponentModel.Design;
using System.Globalization;

public class Atividade13
{
    public static void Executar()
    {
        double nota1, nota2, nota3, nota4, media, novaMedia;

        Console.Write("Informe a primeira nota: ");
        nota1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Informe a segunda nota: ");
        nota2 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Informe a terceira nota: ");
        nota3 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Informe a quarta nota: ");
        nota4 = Convert.ToDouble(Console.ReadLine());

        media = (nota1 + nota2 + nota3 + nota4) / 4;



        Console.WriteLine(Math.Round(media, 1));

        if (media >= 7)
        {
            Console.WriteLine("Aluno aprovado!");
        }
        else if (media < 7)
        {
            Console.WriteLine("O aluno não conseguiu atingir a média, insira o valor da nota de recuperação: ");
            double notaRecuperacao = Convert.ToDouble(Console.ReadLine());
            novaMedia = ((notaRecuperacao + media) / 2);
            Console.WriteLine("Valor nova média: " + Math.Round(novaMedia,1));
             
            if(novaMedia >= 7)
            {
                Console.WriteLine("Aluno aprovado na recuperação!");
            }
            else
            {
                Console.WriteLine($"O aluno não conseguiu obter a média, sua média foi {Math.Round(novaMedia)}");
            }
       }
       
       
       

       
        
      
       
    }
}

