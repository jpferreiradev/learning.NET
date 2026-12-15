public class Atividade24
{
    public static void Executar()
    {

        int valor1, valor2, numeroMultiplo, opcao, mediaNumeros;

        Console.WriteLine("Informe o valor do número 1: ");
        valor1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Informe o valor do número 2: ");
        valor2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Escolha a opção entre 1 a 3");
        Console.WriteLine("1 – Verificar se um dos números lidos é ou não múltiplo do outro ");
        Console.WriteLine("2 - Verificar se os dois números lidos são pares.");
        Console.WriteLine("3 - Verificar se a média dos dois números é maior ou igual a 7.");
        opcao = Convert.ToInt32(Console.ReadLine());

        if(opcao == 1)
        {
           numeroMultiplo = valor1 / valor2;
            if(valor1 % valor2 == 0)
            {
                Console.WriteLine("Numeros não multiplos");
            }
            else
            {
                Console.WriteLine("Números multiplos");
            }
        }
        else if(opcao == 2)
        {
            if(valor1 % 2 == 0 && valor2 % 2 == 0)
            {
                Console.WriteLine("Os dois números são pares!");
            }
            else
            {
                Console.WriteLine("Um dos números não é par");
            }
        } else if(opcao == 3)
        {
            mediaNumeros = (valor1 + valor2) / 2;
            if(mediaNumeros >= 7)
            {
                Console.WriteLine("Média igual ou maior que 7");
                Console.WriteLine($"Valor da média = {mediaNumeros}");
            }
            else
            {
                Console.WriteLine("Média abaixo de 7");
            }
        }
        

    }
}


/*
  Escreva um programa que leia dois números inteiros e apresente as opções para usuário escolher o que deseja
realizar:
1 – Verificar se um dos números lidos é ou não múltiplo do outro
2 – Verificar se os dois números lidos são pares
3 – Verificar se a média dos dois números é maior ou igual a 7.
4 – Sair
*/
