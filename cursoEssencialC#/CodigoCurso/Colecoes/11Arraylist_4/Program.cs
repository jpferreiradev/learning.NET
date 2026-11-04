using System.Collections;

Console.WriteLine("### Arraylist 4 - Ordenzar e remover elementos ### \n");

var lista = new ArrayList { "Maria", 5, true, 4.5, null, DateTime.Now};

// verificar se um elemento existe na coleção

var res1 = lista.Contains(5);
bool res2 = lista.Contains("Mari");



Console.WriteLine(res1);
Console.WriteLine(res2);
Console.WriteLine(lista.Contains(null)); // verificando se vai retornar true


// como organizar o elementos do arraylist
Console.WriteLine();
Console.WriteLine("Arraylist não usando o método sort");

var lista2 = new ArrayList { "Maria", "Ana","Zilda","Carlos","Diná" };

foreach (var n in lista2)
{
    Console.Write($"{n} ");
}

Console.WriteLine();
Console.WriteLine();
lista2.Sort();

Console.WriteLine("Arraylist usando o método sort( ARRAYLIST ORDENADO ) ");
Console.WriteLine();
foreach (var n in lista2)
{
    Console.Write($"{n} ");
}

Console.WriteLine();

Console.WriteLine("\n Número de elementos da lista  2 = " + lista2.Count);

lista2.Clear();

Console.WriteLine("\n Número de elementos da lista 2 epois do método Clear = " + lista2.Count);



Console.ReadKey();

