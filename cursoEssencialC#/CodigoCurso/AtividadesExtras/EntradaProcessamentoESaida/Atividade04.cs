public class Atividade04
{
    public static void Executar()
    {
        int a, b, c, d;
        int somaValor1, somaValor2, somaValor3, somaValor4, somaValor5, somaValor6 ;
        int multiplicaoValor1, multiplicaoValor2, multiplicaoValor3, multiplicaoValor4, multiplicaoValor5, multiplicaoValor6;
        

        Console.Write("Informe o valor de A:");
        a = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor de B:");
        b = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor de C:");
        c = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor de D:");
        d = Convert.ToInt32(Console.ReadLine());

        
        somaValor1 = a + b;
        somaValor2 = a + c;
        somaValor3 = a + d;
        somaValor4 = b + c;
        somaValor5 = b + d;
        somaValor6 = c + d;

        multiplicaoValor1 = a * b;
        multiplicaoValor2 = a * c;
        multiplicaoValor3 = a * d;
        multiplicaoValor4 = b * c;
        multiplicaoValor5 = b * d;
        multiplicaoValor6 = c * d;

        Console.WriteLine("Valores adição: ");
        Console.WriteLine(somaValor1);
        Console.WriteLine(somaValor2);
        Console.WriteLine(somaValor3);
        Console.WriteLine(somaValor4);
        Console.WriteLine(somaValor5);
        Console.WriteLine(somaValor6);
        
        Console.WriteLine("Valores multiplicação: ");
        Console.WriteLine(multiplicaoValor1);
        Console.WriteLine(multiplicaoValor2);
        Console.WriteLine(multiplicaoValor3);
        Console.WriteLine(multiplicaoValor4);
        Console.WriteLine(multiplicaoValor5);
        Console.WriteLine(multiplicaoValor6);


        


    }
}


/*
 * Ler quatro valores numéricos inteiros e apresentar o resultado dois a dois da adição e multiplicação entre os
valores lidos, baseando-se na utilização do conceito de propriedade distributiva. Dica: se forem lidas as variáveis
A, B, C e D, devem ser somados e multiplicados os 
valores de A com B
, A com C
e A com D; 
depois B com C
, Bcom D
e por último C com D.
Note que para cada operação serão utilizadas seis combinações. Assim sendo,
devem ser realizadas doze operações de processamento, sendo seis para as adições e seis para as
multiplicações.

*/