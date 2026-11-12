using System.Net;

Console.WriteLine("### Coleção de List<> 2");


var lista = new List<string>() { "Maria", "Ana", "Pedro", "Carlos", "Zé" };

//// Adicionando um item na lista
lista.Add("Marta");
//// Adicionando pelo indice e o objeto
lista.Insert(2, "Bia");

Console.WriteLine(lista.Count + " itens ");

// Adicionado uma nova coleção dentro dos elementos

var lista2 = new List<string>() { "Maria", "Pedro", "Ana" };

string[] array1 = { "Dina", "Carlos", "Pedro" };

// adicionando uma nova coleção

lista2.AddRange(array1);

lista2.InsertRange(1,array1);

Console.WriteLine(lista2.Count + " Itens");

Console.WriteLine();
Console.WriteLine("----- REMOÇÃO DE ITENS DA LISTA ----");
// Removção de itens

var listaInt = new List<int>() { 9, 5, 4, 1, 7, 8, 3, 6, 9, 0 };

listaInt.Remove(7); // Remove o elemento 7
listaInt.RemoveAt(4); // Remove o indice 4
listaInt.RemoveRange(0, 2); // (indice , numeroDeElemenmtosParaRemover) 

Console.WriteLine(listaInt.Count + " itens: ");


Console.WriteLine();
Console.WriteLine(" ----- ACESSAR UM ELEMENTO DA LISTA PELO INDICE ----");

//  Acessar aos elementos 

var listaString = new List<string>() { "Maria", "Ana", "Marcos", "Pedro" };

// acessar um elemento da lista usando indice
var primeiro = listaString[0];
var quarto = listaString[3];

Console.WriteLine(primeiro);
Console.WriteLine(quarto);

listaString[0] = "Zé";
listaString[3] = "Silvia";

Console.WriteLine(listaString[0]);
Console.WriteLine(listaString[3]);
//Console.WriteLine(listaString[9]); Aqui vai acontecer um erro


Console.WriteLine();
Console.WriteLine("---- UTILIZANDO O FOR/ FOREACH ---");


var listaString2 = new List<String>() { "Maria", "Ana", "Pedro", "Carlos", "Zé" };

for(int i = 0; i < listaString2.Count; i++)
//for(int i = 0; i < 3; i++) // Iria até o indice 3
{
    Console.WriteLine($"{listaString2[i]}");
}
Console.WriteLine();
// Usando o forEach

foreach (var nomes in listaString2)
{
    Console.WriteLine($"{nomes}");
}

Console.WriteLine();
Console.WriteLine(" ------- VERIFICA SE O ELEMENTO ESTÁ NA LISTA ---");

var listaString3= new List<String>() { "Maria", "Ana", "Pedro", "Carlos", "Zé" };

var exemplo1 = listaString3.Contains("Maria");
var exemplo2 = listaString3.Contains("Ze");

Console.WriteLine(exemplo1);
Console.WriteLine(exemplo2);


Console.WriteLine();
Console.WriteLine("--------- ORDENAÇÃO E REMOÇÃO DOS ELEMENTOS");

var listaString4 = new List<String>() { "Maria", "Ana", "Pedro", "Carlos", "Zé" };


ExibirLista(listaString4);

// Ordenando a lista
listaString4.Sort();

ExibirLista(listaString4);

// Removendo todos os elementos da lista
listaString4.Clear();
ExibirLista(listaString4);
Console.WriteLine(listaString4.Count + " itens");
Console.WriteLine(" Fim");




Console.ReadKey();

static void ExibirLista(List<string> lista)
{
    Console.WriteLine();
    foreach(var item in lista)
    {
        Console.WriteLine(item);
    }
}