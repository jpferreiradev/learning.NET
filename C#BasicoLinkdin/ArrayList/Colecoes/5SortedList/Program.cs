Console.WriteLine("### SortedList ### \n");


SortedList<int,string> lista = new SortedList<int,string>();

// Adicionar elementos
lista.Add(4, "RJ");
lista.Add(2, "SP");
lista.Add(1, "SC");
lista.Add(3, "MG");

// Ordenação de acordo com a chave
foreach(string estado in lista.Values)
{
    Console.WriteLine(estado);
}

Console.ReadKey();
