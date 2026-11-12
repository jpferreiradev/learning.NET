Console.WriteLine("### List método Find ### \n");

List<string> frutas = new() {"Uva","Banana","Pera", "Maça","Abacate","Laranja","Morango" };


// Usando o Predicado como uma função
var fruta1 = frutas.Find(Procura);
Console.WriteLine($"\n Usando o predicado => {fruta1}");



// Usando a expressão Lambda
var fruta2 = frutas.Find(i => i.Contains('n')); // Aqui tem um exemplo do que é um Lambda
Console.WriteLine($"\n Find com expressão Lambda => {fruta2}");

// Usando o findLast -> Retorna o ultimo elemento
var fruta3 = frutas.FindLast(i => i.Contains('n'));
Console.WriteLine($"\n FindLast :  { fruta3}");


// Não busca um elemento, mas sim o indice do elemento
var fruta4 = frutas.FindIndex(i => i.Contains('n'));
Console.WriteLine($"\n FindIndex : indice = {fruta4} item = {frutas[fruta4]} ");


// Retorna o ultimo indice 
var fruta5 = frutas.FindLastIndex(i => i.Contains('n'));
Console.WriteLine($"\n FindLastIndice : indice = {fruta5} item = {frutas[fruta5]} ");


// Retorna todos os elementos de acordo com o predicado, nesse caso que contem 'n';
var frutas6 = frutas.FindAll(i => i.Contains('n'));

Console.Write("\nFindAll : ");
foreach(var item in frutas6)
{
    Console.Write($"{item} ");
}    

Console.ReadKey();

static bool Procura(string item)
{
    return item.Contains('n');
    //return item.StartsWith('L');
}

// List método Find -> Retorna a primeira ocorrencia
// List método FindLast -> Retorna a ultma ocorrencia que atenda o criterio
// List método FindIndex -> Retorna o indice do primeiro elemento que atenda o primeiro criterio
// List método FindLastIndex ->  Retorna o ultimo indice do elemento que atenda o ultimo elemento do criterio
// List método FindAll -> Retorna todos os elementos que atenda o criterio


/*
 * // Usando a expressão Lambda
var fruta2 = frutas.Find(i => i.Contains('n')); // Aqui tem um exemplo do que é um Lambda
Console.WriteLine($"\n Usando Expressão Lambda => {fruta2}");
Console.ReadKey();
*/
