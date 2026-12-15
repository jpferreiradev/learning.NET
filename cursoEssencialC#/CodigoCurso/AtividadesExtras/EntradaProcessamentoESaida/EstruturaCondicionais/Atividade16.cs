public class Atividade16
{
   public static void Executar()
    {
        int CODIGO;

        Console.Write("Informe o código: ");
        CODIGO = Convert.ToInt32(Console.ReadLine());

        switch (CODIGO)
        {
            case 1:
                Console.WriteLine("Um");
                break;
            case 2:
                Console.WriteLine("Dois");
                break;
            case 3:
                Console.WriteLine("Três");
                break;
              
            if(CODIGO != 1 || CODIGO != 2 || CODIGO != 3)
                {
                    Console.WriteLine("Codigo inválido!");
                }

                
        }
    }
}

