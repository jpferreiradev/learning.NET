public class Atividade09
{
    public static void Executar()
    {

       int valorA, valorB;

        valorA = 4;
        valorB = 5;

        Console.WriteLine("Valor de A atual: " + valorA);
        Console.WriteLine("Valor de B atual: " + valorB);

        valorA = valorB;
        // valorB == valorA
        valorB = valorA;
                
        Console.WriteLine("Valor de A que passa a ser B - Troca:" + valorA);
        Console.WriteLine("Valor de A - Troca " + valorB);


        
        
       
    }
}

/*
 * 
 * Ler dois valores inteiros para as variáveis A e B, efetuar a troca dos valores de modo que a variável A passe a
possuir o valor da variável B, e a variável B passe a possuir o valor da variável A. Apresentar os valores trocados 
 
 */