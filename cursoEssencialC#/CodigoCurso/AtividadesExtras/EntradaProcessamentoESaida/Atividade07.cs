public class Atividade07
{
    public static void Executar()
    {
        int valorIdade, valorAno = 365, valorMes = 12,conversaoIdadeMes,conversaoIdadeDias ;

        Console.WriteLine("Informe a sua idade: ");
        valorIdade = Convert.ToInt32(Console.ReadLine());
        conversaoIdadeMes = valorMes * valorIdade;
        conversaoIdadeDias = valorAno * valorIdade;

        

        Console.WriteLine(valorIdade + " anos");
        Console.WriteLine(conversaoIdadeMes + " meses");
        Console.WriteLine(conversaoIdadeDias + " dias");


    }
}

/*
 * Faça um algoritmo que leia a idade de uma pessoa expressa em anos, meses e dias e escreva a idade dessa
pessoa expressa apenas em dias. Considerar ano com 365 dias e mês com 30 dias.
 * 
 * 
 */
