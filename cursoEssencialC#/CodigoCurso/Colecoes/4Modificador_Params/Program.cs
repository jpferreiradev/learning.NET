Console.WriteLine("### \n Soma de números inteiros ###");



int[] valores = { 1, 2, 3,4,5};


var resultado = Calcular.Soma(valores);
Console.WriteLine(resultado);

//var resultado2 = Calcular.Soma(new int[] {10,20,30});
var resultado2 = Calcular.Soma(10,20,30,40,50);
Console.WriteLine(resultado2);

Console.ReadKey();

//public class Calcular
//{
//    public static int Soma(int[] numeros)
//    {
//        int total = 0;
//        foreach (int numero in numeros)
//        {
//            total += numero;
//        }
//        return total;


//    }
//}

// Usando paramets

public class Calcular
{
    public static int Soma(params int [] numeros)
    {
        int total = 0;
        foreach (int numero in numeros)
        {
            total += numero;
        }
        return total;


    }
}


// Crie um programa para calcular a soma de um número variavel de números inteiros. (Criar um método que aceite um número ilimitado de argumamentos), usando um parâmetro do tipo Array