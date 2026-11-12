public class Atividade11
{
public static void Executar()
    {

        int numero1, numero2, numero3;


        Console.Write("Informe o valor do número 1: ");
        numero1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor do número 2: ");
        numero2 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor do número 3: ");
        numero3 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($" Os números são esses aqui: {numero1} , {numero2} , {numero3}");
        Console.WriteLine();
           
         if(numero1 > numero2 && numero1 > numero3)
        {
            Console.WriteLine($"{numero1} > {numero2} > {numero3}");
        } 
        
        else if(numero2 > numero1 && numero2 > numero3)
        {
            Console.WriteLine($"{numero2} > {numero1} > {numero3}");
        }
        else if (numero3 > numero2 && numero3 > numero2)
        {
            Console.WriteLine($"{numero3} > {numero2} > {numero1}");
        }


    }


}

//Escreva um programa que leia 3 números inteiros e imprima na tela os valores em ordem decrescente.
