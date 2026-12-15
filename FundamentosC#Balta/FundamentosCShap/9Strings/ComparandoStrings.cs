public class ComparandoStrings
{

    public static void Executar()
    {

        var texto = " Esse texto é um teste ";
        Console.WriteLine(texto.CompareTo("Testando"));

        Console.WriteLine(texto.Contains("teste"));
        Console.WriteLine(texto.Contains("Teste"));
        Console.WriteLine(texto.Contains("Teste",StringComparison.OrdinalIgnoreCase));
        Console.WriteLine(texto.StartsWith("Este"));
        Console.WriteLine(texto.EndsWith("xpro"));

        Console.WriteLine(texto.Equals("Este texto é um teste"));

        Console.WriteLine(texto.IndexOf("é"));
        Console.WriteLine(texto.LastIndexOf("s"));

        // Outros métodos uteis

        Console.WriteLine(texto.Insert(5,"AQUI")); // Parametro ( Indice, string) 
        Console.WriteLine(texto.Remove(5,5)); // Parametro ( Indice, Indice)
        Console.WriteLine(texto.Length); // tamanho da string

        // Remover os espaços
        Console.WriteLine(texto.Trim());

        // Substituir caracteres
        Console.WriteLine(texto.Replace("e","X"));

        // quebrar a string em partes
        var divisao = texto.Split(" ");
        Console.WriteLine(divisao[0]);
        Console.WriteLine(divisao[1]);
        Console.WriteLine(divisao[2]);
        Console.WriteLine(divisao[3]);
        Console.WriteLine(divisao[4]);



    }
}