using System.Globalization;

public class Atividade36
{
    public static void Executar()
    {

        int numero, quantMaior, quantMenor, i;

        i = 0;
        quantMaior = 0; quantMenor = 0;

        while (i <= 10)
        {
            Console.WriteLine($" i = {i}");
            i++;

            if (i > 0)
            {
                Console.WriteLine(i);
            }
            if (i < 0)
            {
                Console.WriteLine(i);
            }
        }

        //Console.WriteLine("Quantidade par:  " + quantMaior);

        //Console.WriteLine("Quantidade impar: " + quantMenor);

    }
}