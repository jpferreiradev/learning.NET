public class InterpolacaoStrings
{
    public static void Executar()
    {


        var price = 10.2;

        var texto = string.Format("O preço do produto é {0} apenas na promoção", price);

        Console.WriteLine(texto);
        
        // Interpolação de strings
        Console.WriteLine($"O preço do produto é {price} apenas na promoção");

    }
}