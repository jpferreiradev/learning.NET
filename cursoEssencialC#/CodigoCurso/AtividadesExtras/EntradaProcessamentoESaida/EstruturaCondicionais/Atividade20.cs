public class Atividade20
{
    public static void Executar()
    {
        int valor, valorA, valorB;

        Console.Write("Informe um valor:");
        valor = Convert.ToInt32(Console.ReadLine());

        if (valor < 0)
        {
            valorB = valor;
            Console.WriteLine("Valor negativo armazenado em B: " + valorB);
        }
        else
        {
            valorA = valor;
            Console.WriteLine("Valor positivo armazenado em A: " + valorA);
        }
    }
}


/*
   Faça um programa que leia um número. Se positivo armazene-o em A, se for negativo, em B. No final mostrar o
resultado
*/