Console.WriteLine("### Queue ### \n ");

// Lista desordenada
List<int> numeros = new List<int> { 1, 0, 9, 6, 3, 5, 8, 7, 4 };

// Lista ordenada
numeros.Sort();
foreach (int numero in numeros)
{
    Console.WriteLine(numero);
}

Console.WriteLine();
Console.WriteLine(" --- Exemplo Queue --- \n ");

Queue<string> listas = new Queue<string>();

listas.Enqueue("Olá");
listas.Enqueue("pessoal");
listas.Enqueue("do Linkdin");

foreach (string lista in listas)
{
    Console.WriteLine(lista); // Mesma ordem que foram inseridos
}

Console.WriteLine();
Console.WriteLine("---- Removendo o elemento");

string elem = listas.Dequeue();

foreach (string lista in listas)
{
    Console.WriteLine(lista); 
}

// Verificar quantos elementos tem, ele retorna um int

int total = listas.Count();
Console.WriteLine("Tamanho:" + total);

// verificar qual é primeiro elemento da lista

Console.WriteLine(" -------- ");
Console.WriteLine(listas.Peek());

Console.ReadKey();
