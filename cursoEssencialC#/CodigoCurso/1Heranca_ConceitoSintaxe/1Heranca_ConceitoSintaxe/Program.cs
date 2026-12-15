Console.WriteLine(" ### Herança ###");


Funcionario funci = new();

funci.Nome = "José";
funci.Email = "jose@email.com";
funci.Empresa = "Google Inc";
funci.Salario = 9000;

Console.WriteLine("Funcionario:");
Console.WriteLine("Empresa:" + funci.Empresa);
Console.WriteLine("Salário :" + funci.Salario);
funci.Identificar();
Console.WriteLine();

Aluno aluno = new Aluno();
aluno.Nome = "João";
aluno.Email = "joão@email.com";
aluno.Curso = "Engenharia";
aluno.Nota = 9;

Console.WriteLine("Aluno:");
Console.WriteLine("Nome do curso: " + aluno.Curso);
Console.WriteLine("Nota do aluno: " + aluno.Nota);
aluno.Identificar();



Console.ReadLine();


public class Pessoa
{
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public void Identificar()
    {
        Console.WriteLine($"{Nome} - {Email}");
    }
}

public class Funcionario : Pessoa
{
    public string? Empresa {  get; set; }
    public decimal Salario { get; set; }
}

public class Aluno : Pessoa
{
    public string? Curso { get; set; }
    public int Nota { get; set; }
}