Console.WriteLine(" ### Strings ### \n");


string frase = " O dia está lindo!!!!";


Console.WriteLine(frase.Substring(0, 5));

Console.WriteLine();

Console.WriteLine(frase.Replace("lindo", "chuvoso"));

//frase.Trim(); // Remove espaços da string
//frase.TrimEnd(); // Remove espaços apenas ao final da  string
//frase.TrimStart(); // Remover os espaços apenas no inicio da string

Console.WriteLine();
Console.WriteLine(frase.Trim('!'));

// PadLeft - Adiciona caracteres que nos definirmos  até que a nossa string tenha o tamanho que nos queremos
Console.WriteLine();
string cpf = "345678900";

Console.WriteLine(cpf.PadLeft(11, '0'));

// Concatenar strings
Console.WriteLine();
string frase2 = frase + "Ensolarado";
Console.WriteLine(frase2);

// Interpolação de strings, traz uma maneira mais fácil e simples para trabalhar com strings
Console.WriteLine();
string frase3 = $"{frase} Ensolarado";
Console.WriteLine(frase3);

Console.ReadKey();

