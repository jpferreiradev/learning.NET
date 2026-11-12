Console.WriteLine("#\n## Classe Random ###");


//Random random = new Random();
//Random random2 = new Random(2023); // Com base nessa semente!

//Console.WriteLine(random.Next());
//Console.WriteLine(random.Next(20)); // valor maximo
//Console.WriteLine(random.Next(10,20)); // valor nesse intervalo entre 10 e 20
//Console.WriteLine(random.NextDouble()); // valores aleatorios entre 0 e 1;

//Console.WriteLine();

//// Usando for

//for (int i = 0; i < 6; i++)
//{
//    Console.WriteLine(random2.Next());
//}
//Console.WriteLine();
//// Usando byte
//byte[] randBytes = new byte[10];
//Random random3 = new Random(2023);
// random3.NextBytes(randBytes);

//for (int i = 0; i < 6; i++)
//{
//    Console.WriteLine(randBytes[i]);
//}


// Simular um sorteio de uma loteria

Console.WriteLine("Sorteio da Megasena");

Random randoMega = new Random();
int[] numerosSorteados = new int[6];

for (int i = 0; i < 6; i++)
{
    int numeroAleatorio;
    do
    {
        numeroAleatorio = randoMega.Next(1, 61); // Aqui é para o numero que foi sorteado, não seja sorteado antes
    }
    while (numerosSorteados.Contains(numeroAleatorio));

    numerosSorteados[i] = numeroAleatorio;
}

Array.Sort(numerosSorteados); // Ordem crescente

Console.WriteLine("Numeros sorteados\n");
Console.WriteLine(string.Join(" ",numerosSorteados));


Console.ReadKey();
