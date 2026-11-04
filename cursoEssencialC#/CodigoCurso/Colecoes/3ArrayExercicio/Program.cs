
Console.Write("Informe a quantidade de alunos e notas: ");
int valor = Convert.ToInt32(Console.ReadLine());


string[] nomes = new string[valor];
double[] notas = new double[valor];

for(int i = 0; i< nomes?.Length; i++)
{
    Console.WriteLine($"Informe o {i+1} nome:");
    nomes?[i] = Console.ReadLine();
    Console.WriteLine($"Informe a {i + 1} nota: ");
    notas[i] = Convert.ToDouble(Console.ReadLine());

}

Console.WriteLine("Aqui estão os nomes: ");

foreach (string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine();
Console.WriteLine("Aqui estão as notas: ");

foreach (double nota in notas)
{
    Console.WriteLine(nota);
}


double soma = 0.0;

for(int i = 0; i < notas.Length; i++)
{
    soma += notas[i];
    
}

double media = soma / notas.Length;
Console.WriteLine("Valor da soma:" + soma);
Console.WriteLine("Aqui está a média aritmética: " + media);




Console.ReadKey();