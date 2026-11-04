Console.WriteLine("### Arrays bidimentsionais ### \n");

int[,] a;
a = new int[2, 2];

a[0, 0] = 10;
a[0, 1] = 11;
a[1, 0] = 12;
a[1, 1] = 13;


Console.WriteLine("---  Array A ----");
Console.WriteLine(a[0,0]);
Console.WriteLine(a[0,1]);
Console.WriteLine(a[1,0]);
Console.WriteLine(a[1,1]);


// Outro array bidimensional

//int[,] b = new int[2, 2] { { 20, 30 }, { 40, 50 } };
// simplicando o array
int[,] b = { { 20, 30 }, { 40, 50 } }; // Simplicando o array

Console.WriteLine("\n ---Array B--- ");
Console.WriteLine(b[0,0]);
Console.WriteLine(b[0,1]);
Console.WriteLine(b[1,0]);
Console.WriteLine(b[1,1]);
//Console.WriteLine(b[0,0]);


Console.ReadKey();

