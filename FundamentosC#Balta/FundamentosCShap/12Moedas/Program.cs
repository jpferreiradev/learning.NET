

using System.Globalization;

decimal valor = 10.25m;
decimal valor2 = 10536.25m; 
Console.WriteLine(valor);


// Formatação de moedas 
// CultureInfo.CreateSpecificCulture (P,G,C,E,E-04,F,N)

var culture = CultureInfo.CreateSpecificCulture("pt-BR");


Console.WriteLine(valor.ToString("C",culture));
//Console.WriteLine(valor.ToString("C", CultureInfo.CreateSpecificCulture("pt-BR")));

Console.WriteLine(valor2.ToString("C",culture));


// Classe Math, operações matematicas
Console.WriteLine();

Console.WriteLine(Math.Round(valor2));
Console.WriteLine(Math.Ceiling(valor2));
Console.WriteLine(Math.Floor(valor2));


Console.ReadKey();