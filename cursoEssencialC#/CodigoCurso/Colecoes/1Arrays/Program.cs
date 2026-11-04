// declaração do array
int[] numeros;

// aloquei memoria
numeros = new int[10] { 1, 2, 3,4,5,6,7,8,9,10 };


// exemplos de como pode ser criados e a sinxtaxe
string[] nomes = { "Ana", "Maria", "Marta", "Paulo", "Carlos" };

// Exemplo de como acessa os elementos do array, os indices 
Console.WriteLine(nomes[0]);
Console.WriteLine(nomes[1]);
Console.WriteLine(nomes[2]);
Console.WriteLine(nomes[3]);
Console.WriteLine(nomes[4]);

//string[] nomes1 = new string[] { "Ana", "Maria", "Marta", "Paulo", "Carlos" };
//string[] nomes3 = { "Ana", "Maria", "Marta", "Paulo", "Carlos" };

// declarando um array
int[] numeros1;

// alocar memoria
numeros1 = new int[3];

// atribuindo valores ao array
numeros1[0] = 1;
numeros1[1] = 2;
numeros1[2] = 3;


// Usando um laço for
Console.WriteLine();
Console.WriteLine(" ----- USANDO O LAÇO FOR ----");

for(int i = 0; i < numeros.Length; i++)
{
    Console.WriteLine($"Elemento de índice {i} : {numeros[i]}");
}

Console.WriteLine();

for(int i = 0; i < nomes.Length; i++)
{
    Console.WriteLine($"Elementos de índice {i} : {nomes[i]}");
}

Console.WriteLine();
Console.WriteLine("---Usando o forEach ----");



Console.WriteLine("# Exemplo FOREACH #");
foreach(int numero in numeros)
{
    Console.Write(" " + numero);
}


Console.WriteLine();
Console.WriteLine(" ### Usando ForEach com String ");
Console.WriteLine();
foreach (string nome in nomes)
{
    Console.Write(" " + nome);
}

Console.ReadKey();