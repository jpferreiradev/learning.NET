Console.WriteLine("# Estrutura While e for # \n");

// Vai sempre repetir um bloco de comandos enquanto uma condição for true


//int i = 0;

//while(i <= 10)
//{
//    Console.WriteLine(i);
//    i++; // incremento de variavel
//}


int[] ariInt = new int[] { 1, 2, 3, 4, 5 };
int i = 0;
while(i < ariInt.Length)
{
    int numero = ariInt[i];
    Console.WriteLine(numero);
    i++;
}

Console.WriteLine();
// for

for(int j = 0; j <= 10; j++)
{
    Console.WriteLine(j);
}

Console.WriteLine();

for (int j = 0; j <= ariInt.Length; j++)
{
    int numero = ariInt[i];
    Console.WriteLine(numero);
}

Console.WriteLine();
Console.WriteLine();
// Utilizando o forEach, sempre trabalhando em cima de uma lista

int[] numeros = new int[] { 1, 2, 3, 4, 5 };

foreach( int numero in numeros)
{
    Console.WriteLine(numero);
}




Console.ReadKey();
