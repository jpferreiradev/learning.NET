


MeuMetodo();

string nome = RetornaNome("JP","Ferreira");
Console.WriteLine(nome);

static void MeuMetodo()
{
    Console.WriteLine("c# é legal!");
}

static string RetornaNome(string nome, string sobrenome,int idade = 35)
{
    return nome + " " +  sobrenome + " tem " + idade.ToString();
}

Console.ReadKey();