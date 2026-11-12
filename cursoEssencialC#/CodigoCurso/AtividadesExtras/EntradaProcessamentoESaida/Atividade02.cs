public class Atividade02
{
    public static void Executar()
    {

        double contacaoDolar, valorEmReais, conversaoDolarReal, valorCoversao;

        Console.WriteLine("Qual o valor da contação do dólar hoje: ");
        contacaoDolar = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Informe a o valor da ser convertido em reais para dólar: ");
        valorEmReais = Convert.ToDouble(Console.ReadLine());
        conversaoDolarReal = valorEmReais / contacaoDolar;
        Console.WriteLine($"O valor de reais para dólares é: {conversaoDolarReal} ");

    }
}

//500 ÷ 5 = 100 dólares.