Console.WriteLine("### Herança Construtores ###\n");

Aluno aluno1 = new();
Aluno aluno2 = new("José");


Console.ReadKey();

// base 
class Pessoa
{
    public Pessoa()
    {
        Console.WriteLine("Construtor classe Pessoa");
    }
    public Pessoa(string nome)
    {
        Console.WriteLine("Construtor da classe Pessoa com parametro");
    }
}

// derivada
class Aluno : Pessoa
{
    public Aluno() : base () // Chamando o construtor da classe base
    {
        Console.WriteLine("Construtor classe aluno");
    }
    public Aluno(string nome) : base (nome) 
    {
        Console.WriteLine("Construtor da classe Aluno com parametro");
    }
}