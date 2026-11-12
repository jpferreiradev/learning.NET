public class Atividade10
{
    public static void Executar()
    {

        int valorModulo;

        Console.Write("Informe o valor do modulo: ");
        valorModulo = Convert.ToInt32(Console.ReadLine());
        
        if(valorModulo >= 0)
        {
            Console.WriteLine("Valor módulo: " + valorModulo);
        } else if(valorModulo <= 0)
        {
            Console.WriteLine("Valor negativo módulo: " + (valorModulo += 1));
        }

        
        
        
       
    }
}

/*
 * 
 * Escreva um programa que leia um número inteiro e exiba o seu módulo.
O módulo de um número x é:
x se x é maior ou igual a zero
x * (-1) se x é menor que zero 
 
 */