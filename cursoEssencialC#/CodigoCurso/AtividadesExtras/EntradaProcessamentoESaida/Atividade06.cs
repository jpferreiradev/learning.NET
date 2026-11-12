public class Atividade06{

    public static void Executar()
    {
        decimal volume, raio, altura, volumeLataOleo;
        

        Console.WriteLine("Informe o valor do raio:");
        raio = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine("Informe o valor da altura");
        altura = Convert.ToDecimal(Console.ReadLine());
        volumeLataOleo = (decimal) Math.PI * (raio * raio * altura);
        //3.14159 
        
       Console.WriteLine("O volume de uma lata d e óleo é: " + volumeLataOleo );

    }

}

/*
 * Calcular e apresentar o valor do volume de uma lata de óleo, utilizando a fórmula:
V = 3.14159 * R * R * A
Onde as variáveis: V, R e A representam respectivamente o volume, o raio e a altura.
 */