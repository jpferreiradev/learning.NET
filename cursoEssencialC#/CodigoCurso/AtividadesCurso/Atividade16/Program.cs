

using Atividade16;
using System.Collections.Immutable;
using System.Globalization;

List<Aluno> alunos = FonteDados.GetAlunos(); // Retornando a lista de alunos

// Questão 01
ExibirAlunos(alunos);

// Questão 02 - Adicionar mais objetos tipo Aluno
Aluno bia = new Aluno() { Nome = "Bia", Nota = 7.75 };
Aluno mario = new Aluno() { Nome = "Mario", Nota = 8.95 };

alunos.Add(bia);
alunos.Add(mario);

ExibirAlunos(alunos);

// Questão 03 - Localizar o aluno e remover o aluno

// Lembre-se do predicado, aqui ele utiliza o lambda
var aluno1 = alunos.Find(n => n.Equals("Amanda")); // Localizando um objeto
alunos.Remove(aluno1); // Removendo um objeto

ExibirAlunos(alunos);


// Questão 04 - Ordenar a lista pelo nome e exibir a lista ordenada

//alunos.Sort(); Aqui vai dar execeção

var listaOrdenada = alunos.OrderBy(n => n.Nome).ToList(); // Lista ordenada por Nome
//var listaOrdenada = alunos.OrderBy(n => n.Nota).ToList(); -> Lista ordenada por nota

ExibirAlunos(listaOrdenada);

// Questão 05 - Obter lista de alunos nota >= 8

var alunosNotaOito = alunos.FindAll(n => n.Nota >= 8); // Isso aqui é massa demais! // Ele usa expressão lambda, ESTUDAR MAIS ISSO! 
//ExibirAlunos(alunosNotaOito);

Console.WriteLine("\nAlunos com nota maior que 8\n");

foreach (var item in alunosNotaOito)
{
    Console.WriteLine($"{item.Nome} \t {item.Nota}");
}





static void ExibirAlunos( List<Aluno> alunos)
{
    Console.WriteLine("\n Relação de alunos");
    Console.WriteLine("\nNome \tNota");


    var somaNotas = 0.0;

    foreach (var item in alunos)
    {
        Console.WriteLine($"{item.Nome} \t{item.Nota}");
        somaNotas += item.Nota;


    }

    var mediaNotas = somaNotas / alunos.Count; // Método Count ( Tamanho da List) 
    Console.WriteLine($"\nMédia das notas : {Math.Round(mediaNotas, 2)}"); // ´Método Round para definir as casas decimais
    Console.WriteLine($"\nTotal de alunos: {alunos.Count()}");
}




Console.ReadKey();

