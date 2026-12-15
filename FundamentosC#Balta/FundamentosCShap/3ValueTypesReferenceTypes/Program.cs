
// Tipos de valor 

int x = 25;
int y = x; // -> Atribuição é uma copia desse valor

Console.WriteLine(x);
Console.WriteLine(y);

x = 32;
Console.WriteLine(x);
Console.WriteLine(y); // Ele é uma copa de X

Console.WriteLine();
Console.WriteLine(" Tipo de referencia");
// Tipo de valor

var arr = new string[2]; // Tipo referencia, tudo o que fizer em um vai alterar no outro;
arr[0] = "Item 1";

var arr2 = arr;

Console.WriteLine(arr[0]);
Console.WriteLine(arr2[0]);

arr[0] = "Item 2";
Console.WriteLine(arr[0]);
Console.WriteLine(arr2[0]);