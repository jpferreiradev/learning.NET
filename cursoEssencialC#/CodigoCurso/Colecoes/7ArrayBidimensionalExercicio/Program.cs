Console.WriteLine("### Atividade Array Multimensionais ### \n");

Console.WriteLine("Atribuindo dados a um array de string com 2 linhas e 5 colunas [2,5] \n");
Console.WriteLine("{Maria, Paulo, Marta,Pedro,Carlos");
Console.WriteLine("{Silvia,Pedro,Alicia,Manoel,Paula");
Console.WriteLine();

// declarar e alocar memoria para o array
// Aqui está sendo feito para atribuir os valores iniciais do array
string[,] alunos = new string[2, 5]; // aqui no caso é um array bidimensional , alunos[i,j]

for (int i = 0; i < alunos.GetLength(0); i++) // Dimensão -> alunos.getLength(0) -> 2 linhas
{
	for (int j = 0; j < alunos.GetLength(1); j++) // Dimensão -> alunos.getLength(1) -> 5 colunas

    {
        Console.WriteLine($"Informe o valor para o elementos na posição [{i},{j}]");
        alunos[i, j] = Console.ReadLine();
    }
}

Console.WriteLine("Contéudo do array alunos \n");

// acessando os array e exibindo cara um do elementos do array
for (int i = 0; i < alunos.GetLength(0); i++) // Dimensão -> alunos.getLength(0) -> 2 linhas
{
    for (int j = 0; j < alunos.GetLength(1); j++) // Dimensão -> alunos.getLength(1) -> 5 colunas

    {
        Console.Write($"[{i},{j}] = {alunos[i,j]}\t ");
    }
    Console.WriteLine();
}

Console.ReadKey();



//string[,] nomes = { { "Maria", "Paulo", "Marta", "Pedro", "Carlos" }, { "Silva", "Amanda", "Manuel", "Paula", "Alicia" } };


//for (int i = 0; i < nomes.GetLength(0); i++)
//{
//    for (int j = 0; i < nomes.GetLength(1); j++)
//    {
//        Console.Write(nomes.GetLength(0) + " ");
//        Console.Write(nomes.GetLength(1) + " ");
//    }
//}

//Console.WriteLine();
//Console.WriteLine("For Eaach");

//foreach (var nome in nomes)
//{
//    Console.Write(nome + " ");
//}
