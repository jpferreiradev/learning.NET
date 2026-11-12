

public class Atividade01
{
    public static void Executar()
    {

        int quantidadePeca, quantidadeMaxima, quantidadeMinima;
        double valorPeca, estoqueMedio, conversaoQuantidadePeca;

        Console.WriteLine("Informe o valor da peça: ");
        valorPeca = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Informe a quantidade da/das peças:  ");
        quantidadePeca = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Informe a quantidade máxima das peças: ");
        quantidadeMaxima = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Informe a quantidade minima das peças: ");
        quantidadeMinima = Convert.ToInt32(Console.ReadLine());

        estoqueMedio = (quantidadeMaxima + quantidadeMinima) / 2 ;
        conversaoQuantidadePeca = valorPeca * quantidadeMaxima;

        Console.WriteLine($"O valor da peça {valorPeca}");
        Console.WriteLine($"Valor da peça por quantidade: {conversaoQuantidadePeca}");
        Console.WriteLine($"Estoque médio da peça é: {estoqueMedio}");




    }
}