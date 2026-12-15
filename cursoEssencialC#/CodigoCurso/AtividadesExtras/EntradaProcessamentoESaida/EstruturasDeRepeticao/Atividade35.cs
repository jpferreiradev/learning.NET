public class Atividade35
{
    public static void Executar()
    {

        int[] arr = { 8, 2, 6 };

        int y = 0;

        foreach (int x in arr)
        {

            y += x / 2;

        }

        Console.Write(y);

    }
}