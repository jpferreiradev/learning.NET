public class Atividade08
{
    public static void Executar()
    {

        int numero1, numero2;

        Console.Write("Informe o valor do primeiro número: ");
        numero1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Informe o valor do segundo número: ");
        numero2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Valor do número 1" + numero1);
        Console.WriteLine("Valor do número 1" + numero2);

        Console.WriteLine($" Igual :{numero1 == numero2}");
        Console.WriteLine($"Não igual: {numero1 != numero2}");
        Console.WriteLine($"Maior : {numero1 > numero2}");
        Console.WriteLine($"Menor: {numero1 < numero2}");
        Console.WriteLine($"Maior ou igual: {numero1 >= numero2}");
        Console.WriteLine($"Menor ou igual: {numero1 <= numero2}");
        
    }
}

/*
Escrever um programa que leia dois números inteiros e mostre todos os relacionamentos de ordem existentes
entre eles. Os relacionamentos possíveis são: Igual, Não igual, Maior, Menor, Maior ou igual, Menor ou igual.
*/