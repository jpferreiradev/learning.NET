
string[] nomes = { "Ana", "Maria", "Dinair", "Paulo", "Carlos", "Beatriz" };

Console.WriteLine("\n\nExibindo o array original...");
ExibeArray(nomes);

Console.WriteLine("\n\nInvertendo a ordem do array...");
Array.Reverse(nomes); // Invertendo o array
ExibeArray(nomes);

Console.WriteLine("\n\n Ordenando o array...");
Array.Sort(nomes);
ExibeArray(nomes);


Console.WriteLine("\n\n Localizando um item no array...");
Console.WriteLine("Infome o nome: ");
string nome = Console.ReadLine();

var indice = Array.BinarySearch(nomes, nome); //informa o nome do array, e aonde você quer fazer a busca

if(indice >= 0)
{
    Console.WriteLine($"\n{nome} foi encontrado com índice = {indice}");
}
else
{
    Console.WriteLine($"\n{nome} não foi encontrado! ");
}   


Console.ReadKey();

static void ExibeArray(string[] nomes)
{
    foreach (var nome in nomes)
    {
        Console.Write($"{nome}  ");
    }
}