public class Atividade23
{
    public static void Executar()
    {
        int valor1, valor2, adicao, subtracao, multiplicacao, divisao, opcao;

        Console.WriteLine("Informe o valor do número 1: ");
        valor1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Informe o valor do número 2: ");
        valor2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Escolha a opção entre 1 a 4");
        Console.WriteLine("1 - Adição: ");
        Console.WriteLine("2 - Subtração: ");
        Console.WriteLine("3 - Multiplicação: ");
        Console.WriteLine("4 - Divisão: ");
        opcao = Convert.ToInt32(Console.ReadLine());
        
        if(opcao == 1)
        {
            Console.WriteLine($"Valor adição = {valor1 + valor2}");
        }
        else if(opcao == 2)
        {
            Console.WriteLine($"Valor subtração = {valor1 - valor2}");
        } else if(opcao == 3)
        {
            Console.WriteLine($"Valor Multiplicação = {valor1 * valor2}");
        } else if(opcao == 4)
        {
            Console.WriteLine($"Valor divisão = {valor1 / valor2}");
        }
            
    }
}
