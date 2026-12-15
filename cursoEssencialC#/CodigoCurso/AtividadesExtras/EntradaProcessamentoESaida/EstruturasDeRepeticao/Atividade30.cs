public class Atividade30
{
    public static void Executar()
    {
        Console.WriteLine("Informe um número: ");
        int valor = Convert.ToInt32(Console.ReadLine());


        for(int i = 0; i < 11; i++)
        {
            // 3 x 1 = 3
            Console.WriteLine($"{valor} x {i} = {valor * i}  ");
        }

    }
}