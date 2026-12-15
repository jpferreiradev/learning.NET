

Aluno aluno = new();

aluno.Nome = "Maria";
aluno.Curso = "Quimica";
Console.WriteLine(aluno.Saudacao());


Console.ReadKey();

class Pessoa
{
    public string? Nome { get; set; }

    public string Saudacao() => $"Oi, eu sou  o(a) {Nome}";
}

class Aluno : Pessoa
{
    public string? Curso {  get; set; }
    public new string Saudacao() => $"Oi, eu sou  o(a) {Nome} do curso {Curso}."; // Usando new, você quer realmente ocultar o membro da classe Base

}