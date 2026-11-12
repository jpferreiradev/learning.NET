Console.WriteLine("### List e IEnumerable ### \n");

var limiteCredito = new List<Limite>();

for(int i = 0; i < 16; i++)
{
    limiteCredito.Add(new Limite() { Numero = i });
}

var limitesComRestricao = limiteCredito.Where(x => x.AnaliseLimite()).ToList(); // Conversão Inumerable para List<T> 
//var limitesComRestricao = limiteCredito.Where(x => x.AnaliseLimite()); // Coleção somente leitura ( IEnumerable) 

//if(limitesComRestricao.Count() > 3)
//{
//    Console.WriteLine(" \n### Temos mais de 3 limites com restrição");

//}

//if (limitesComRestricao.Count() > 5)
//{
//    Console.WriteLine(" \n### Temos mais de 5 limites com restrição");

//}

var primeiroLimiteComRestricao = limitesComRestricao.FirstOrDefault();
Console.WriteLine($" \n## {primeiroLimiteComRestricao?.Numero}");

Console.WriteLine("\nFim do processamento...");

Console.ReadKey();

public class Limite
{
    public int Numero {  get; set; }
    private bool isRestricao;

    public Limite()
    {
        var semente = Guid.NewGuid().GetHashCode();
        var numeroAleatorio = new Random(semente).Next(1, 4);
        isRestricao = numeroAleatorio == 1;
    }

    public bool AnaliseLimite()
    {
        Console.WriteLine($"Execute análise de limite de Crédito para o limite {Numero}");
        return isRestricao;
    }
}