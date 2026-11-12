public class Atividade12
{
    public static void Executar()
    {
        int numero1, numero2, valorDiferente;


        Console.Write("Informe o valor do número 1: ");
        numero1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor do número 2: ");
        numero2 = Convert.ToInt32(Console.ReadLine());

        if(numero1 > numero2)
        {
            valorDiferente = numero1 - numero2;
            Console.WriteLine($"Valor diferença: {valorDiferente}");

        }
        else
        {
            valorDiferente = numero2 - numero1;
            Console.WriteLine($"Valor diferença: {valorDiferente}");
        }

        

    }   
}

