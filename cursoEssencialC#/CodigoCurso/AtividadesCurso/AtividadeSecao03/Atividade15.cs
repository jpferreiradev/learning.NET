using System.Runtime.InteropServices;

public class Atividade15
{
    public static void Executar()
    {

        Console.Write("Informe a quantidade de nomes: ");
        int valor = Convert.ToInt32(Console.ReadLine());

        string[] nomes = new string[valor];

        for(int i = 0; i < nomes.Length; i++)
        {
            Console.WriteLine($"Informe {i+1} nome: ");
            nomes[i] = Console.ReadLine();
        }

        Console.WriteLine("Os nomes são esses: ");
        foreach(string s in nomes)
        {
            Console.WriteLine(s);
        }   
        

    }


    
}