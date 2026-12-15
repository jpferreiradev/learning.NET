public class Atividade25
{
    public static void Executar()
    {

        double altura,pesoIdeal;
        char sexoPessoa;

        Console.Write("Informe a sua altura: ");
        altura = Convert.ToDouble(Console.ReadLine());
        Console.Write("Informe o seu genêro sexual: ");
        sexoPessoa = Convert.ToChar(Console.ReadLine());

        if(sexoPessoa == 'M' || sexoPessoa == 'm')
        {
            Console.WriteLine($"Sua altura é {altura}");
            pesoIdeal = (72.7 * altura) - 58;
            Console.WriteLine($"Seu peso ideal é {Math.Round(pesoIdeal,2)} kg");
        } 
        else if(sexoPessoa == 'f' || sexoPessoa == 'F')
        {
            Console.WriteLine($"Sua altura é {altura}");
            pesoIdeal = (62.1 * altura) - 44.7;
            Console.WriteLine($"Seu peso ideal é {Math.Round(pesoIdeal,2)} kg ");
        }


    }
}


/*
 * 
 * 
 * Tendo como dados de entrada a altura e o sexo de uma pessoa, faça um programa que calcule seu peso ideal,
utilizando as seguintes fórmulas: (h = altura)
- Para homens: (72.7*h) - 58
- Para mulheres: (62.1 *h) - 44.7
*/