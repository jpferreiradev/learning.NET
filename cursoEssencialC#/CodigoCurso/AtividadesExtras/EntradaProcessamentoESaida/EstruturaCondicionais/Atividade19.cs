public class Atividade19
{
    public static void Executar()
    {

        int valor;

        Console.Write("Informe um valor:");
        valor = Convert.ToInt32(Console.ReadLine());

        if(valor < 0)
        {
            Console.WriteLine("Valor negativo!");
        }
        else
        {
            Console.WriteLine("Valor positivo!");
        }
    }
}

/*
Faça um programa que leia um número inteiro e mostre uma mensagem na tela indicando se este número é
positivo ou negativo. Pare a execução do programa quando o usuário requisitar.

*/
