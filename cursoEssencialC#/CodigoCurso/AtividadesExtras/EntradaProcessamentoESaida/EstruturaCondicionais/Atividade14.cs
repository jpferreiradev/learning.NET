public class Atividade14
{
    
    public static void Executar()
    {
        int numero1, numero2;

        Console.WriteLine("Informe o valor primeiro número: ");
        numero1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Informe o valor segundo número: ");
        numero2 = Convert.ToInt32(Console.ReadLine());

        if(numero1 > numero2)
        {
            Console.WriteLine($"{numero1} maior e {numero2} é menor");
        }
        else if (numero2 < numero1) 
        {
            Console.WriteLine($"{numero2} maior e {numero1} é menor");
        }
        else if(numero1 == numero2)
        {
            Console.WriteLine("Ambos os números são iguais...");
        }
        

    }
        
        
       
    
}

