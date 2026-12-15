using System.Linq.Expressions;

Console.WriteLine("### Arraylist ### \n");

// Agrupamentos de elementos

int[] numeros = new int[] { 1, 2, 3, 4, 5, };

//int[] numeros = new int[5] { 1, 2, 3, 4, 5, };

//numeros[0] = 1;  retornar um elemento desse array, isso aqui se chama INDICE;
int num = numeros[0] = 1;
//Console.WriteLine(num);


int total = numeros.Length;
Console.WriteLine("Tamanho do array:" + total);

// Tipo List
List<int> listNumeros = new List<int>(); // exemplo de lista
List<int> listNums = new List<int> { 1, 2, 3, 4, 5, }; // exemplo de lista com os elementos

// Metodo Count -> Quantidade de elementos
int coutn = listNums.Count;
listNums.Add(6);
listNums.Remove(3);

int numer = listNums.ElementAt(0); // Posição do elementos que queremos recuperar -> listNums -> listNums[0]
Console.WriteLine(numer);

// remover todos os elementos da lista
listNums.Clear();

foreach(int numero in listNums)
{
    Console.WriteLine(numero);
}

// Em array, listas e coleções o array tambem começa com 0