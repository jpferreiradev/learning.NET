Console.WriteLine(" ## Operadores ## \n");

// Operadores aritméticos : Operadores que retornam um número 

int adicao = 5 + 3;
int subtracao = 5 - 3;
int mulplicacao = 5 * 3;
int divisao = 15 / 3;

int expr = 1 + 2 * 5 - 2 / 2;

// Operasdores relacionais, sempre vão retonar um tipo bool

string cidade1 = "Aracaju";
string cidade2 = "Recife";
int i = 2;
int j = 5;

bool ret = cidade1 == cidade2;
bool ret2 = cidade1 != cidade2;
bool ret3 = i == j;
bool ret4 = i != j;
bool ret5 = i > j;
bool ret6 = i >= j;
bool ret7 = i < j;
bool ret8 = i >= j;




Console.WriteLine(ret);
Console.WriteLine(ret2);
Console.WriteLine(ret3);
Console.WriteLine(ret4);
Console.WriteLine(ret5);
Console.WriteLine(ret6);
Console.WriteLine(ret7);
Console.WriteLine(ret8);


// Operadores lógicos ( Verificar mais de um condição ao mesmo tempo) 

bool ret9 = i == j && cidade1 == cidade2;
bool ret10 = i < j || cidade1 != cidade2;
bool ret11 = !(i < j); // Negacao

Console.WriteLine(ret9);
Console.WriteLine(ret10);
Console.WriteLine(ret11);