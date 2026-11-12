using System.Globalization;

public class Atividade03
    
{
    public static void Executar()
    {

        int idVendedor, codigoPeca, quantidadePeca;
        double precoUnitario, valorFinalVenda, conversaoPorcetagemVenda, valorComissao;

        Console.Write("Informe a identificação do vendendor: ");
        idVendedor = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o código da peça: ");
        codigoPeca = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Informe o valor unitário da peça: ");
        precoUnitario = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Informe a quantidade da peça: ");
        quantidadePeca = Convert.ToInt32(Console.ReadLine());
        valorFinalVenda = precoUnitario * quantidadePeca;
        conversaoPorcetagemVenda = (0.5 * valorFinalVenda) / 100;
        

        Console.WriteLine($"ID vendendor: {idVendedor}");
        Console.WriteLine($"Código Peça: {codigoPeca}");
        Console.WriteLine($"Valor da peça: {precoUnitario}");
        Console.WriteLine($"Quantidade de peça/peças: {quantidadePeca}");
        Console.WriteLine($"Valor final da venda: R$ {valorFinalVenda} reais");
        Console.WriteLine($"Valor da comissão pela venda: {conversaoPorcetagemVenda}");


    }

}

/*
 *
 Faça um programa para pagamento de comissão de vendedores de peças, levando-se em consideração que sua
comissão será de 5% do total da venda e que você tem os seguintes dados:
- Identificação do vendedor
- Código da peça
- Preço unitário da peça
- Quantidade vendida
5 * 8,00 / 100 = 0,40

*/