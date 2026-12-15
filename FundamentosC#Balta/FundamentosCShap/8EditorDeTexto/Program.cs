using System.IO;
using System.Net.WebSockets;
using System.Runtime.InteropServices;

Menu();


Console.ReadKey();

static void Menu()
{
    Console.Clear();
    Console.WriteLine("O que você deseja fazer?");
    Console.WriteLine("1 - Abrir arquivo: ");
    Console.WriteLine("2 - Criar novo arquivo : ");
    Console.WriteLine("0 - Sair : ");
    short opcao = short.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 0: System.Environment.Exit(0); break;
        case 1: Abrir(); break;
        case 2: Editar(); break;
        default: Menu(); break;
    }
}

static void Abrir()
{
    Console.Clear();
    Console.WriteLine("Qual caminho do arquivo: ");
    string path = Console.ReadLine();

    using (var file = new StringReader(path))
    {
        string texto = file.ReadToEnd(); // Exibir o arquivo na tela
        Console.WriteLine(texto);
    }

    Console.WriteLine("");
    Console.ReadLine();
    Menu();

}
static void Editar()
{
    Console.Clear();
    Console.WriteLine("Digite o seu texto abaixo: (ESC pra sair) ");
    Console.WriteLine("---------------- ");
    string texto = "";

    do // Como armazenar uma string em um arquivo
    {
        texto += Console.ReadLine();
        texto += Environment.NewLine;
    }
    while (Console.ReadKey().Key != ConsoleKey.Escape);// Precionar o ESC

    Console.WriteLine(texto);
    Salvar(texto);


}

static void Salvar(string texto)
{
    Console.Clear();
    Console.WriteLine("Qual caminho para salvar o arquivo: ");
    var path = Console.ReadLine();

    // Como abrir e fechar um arquivo no c#
    using (var file = new StreamWriter(path))
    {
        file.Write(texto); 
    }

    Console.WriteLine($"Arquivo {path} salvo com sucesso!");
    Console.ReadLine();
    Menu();
}