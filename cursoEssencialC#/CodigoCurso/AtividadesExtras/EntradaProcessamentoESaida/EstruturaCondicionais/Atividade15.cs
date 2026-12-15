public class Atividade15
{
  public static void Executar()
    {
        int numero;

        Console.Write("Informe um número inteiro: ");
        numero = Convert.ToInt32(Console.ReadLine());

        if(numero > 0 && numero <= 9)
        {
            Console.WriteLine(" Valor válido!");
        }
        else
        {
            Console.WriteLine("Valor inválido! ");
        }

    }
}

