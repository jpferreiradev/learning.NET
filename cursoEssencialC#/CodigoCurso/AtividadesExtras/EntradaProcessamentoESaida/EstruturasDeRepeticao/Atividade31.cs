using System.Reflection.Metadata.Ecma335;

public class Atividade31
{
    public static void Executar()
    {

        int numero, contPar, contImpar, i;

        i = 0;
        contPar = 0; contImpar = 0;
        
        while (i <= 10)
        {
            Console.WriteLine($" i = {i}");
            i++;

            if(i % 2 == 0)
            {
                contPar++;
            }
            else
            {
                contImpar++;
            }
        }

        Console.WriteLine("Quantidade par:  " + contPar);
        
        Console.WriteLine("Quantidade impar: " + contImpar);
        
     

      

    }
}