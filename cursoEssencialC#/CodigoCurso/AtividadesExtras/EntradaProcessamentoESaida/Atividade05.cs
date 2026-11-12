public class Atividade05
{
    public static void Executar()
    {

        int valorLitro = 12;
        double velociadeMedia, tempoViagem, distanciaPercorrida, litrosUsados;

        Console.Write("Informe o tempo gasto na viagem: ");
        tempoViagem = Convert.ToDouble(Console.ReadLine());
        Console.Write("Informe a velocidade média: ");
        velociadeMedia = Convert.ToDouble(Console.ReadLine());
        distanciaPercorrida = tempoViagem * velociadeMedia;
        litrosUsados = distanciaPercorrida / valorLitro;
        Console.WriteLine("Distancia pecorida: " + distanciaPercorrida);
        Console.WriteLine("Quantidade de litros de combustivel da viagem: " + litrosUsados + "l");

        Console.WriteLine("Velocidade média: " + velociadeMedia + " km");
        Console.WriteLine("Tempo gasto da viagem:" + tempoViagem + " /h");
        Console.WriteLine("Distância pecorrida:" + distanciaPercorrida + " km");
        Console.WriteLine("Quantidade de litros de combustivel da viagem: " + litrosUsados + "l");
    }
}

/*
 
 Efetuar o cálculo da quantidade de litros de combustível gasta em uma viagem, utilizando um automóvel que faz
12 Km por litro. Para obter o cálculo, o usuário deve fornecer o tempo gasto na viagem e a velocidade média.
Desta forma, será possível obter a distância percorrida com a fórmula DISTANCIA = TEMPO * VELOCIDADE.

Tendo o valor da distância, basta calcular a quantidade de litros de combustível utilizada na viagem com a
fórmula: LITROS_USADOS = DISTANCIA / 12. O programa deve apresentar os valores da velocidade média,
tempo gasto, a distância percorrida e a quantidade de litros utilizada na viagem. Dica: trabalhe com valores reais.
 * 
 */