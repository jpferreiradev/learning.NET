

var meuArray = new int[5] { 1, 2, 3, 4, 6 };
//int[] meuArray2 = new int[2];

// exemplo de um array com struct
var meuArray2 = new Teste[2];
meuArray2[0] = new Teste(); // Um objeto teste

Console.WriteLine(meuArray[0]);
Console.WriteLine(meuArray2[0].Id);
Console.WriteLine(meuArray[1]);
Console.WriteLine(meuArray[2]);
Console.WriteLine(meuArray[3]);
Console.WriteLine(meuArray[4]);

meuArray[0] = 12;

Console.WriteLine(meuArray[0]);

// Interasção do Array:
Console.WriteLine();

for(int i = 0; i < meuArray.Length; i++)
{
    Console.WriteLine(meuArray[i]);
}

Console.WriteLine();
foreach(var s in meuArray)
{
    Console.WriteLine(s);
}

// Exemplo de struct com string no forEach

var funcionarios = new Funcionario[5];
funcionarios[0] = new Funcionario() { Id = 2578, Nome = "JP" };

Console.WriteLine();
foreach (var funcionario in funcionarios)
{
    Console.WriteLine(funcionario.Id);
    Console.WriteLine(funcionario.Nome);
}


struct Teste
{
    public int Id { get; set; }
}
struct Funcionario
{
    public int Id { get; set; }
    public string Nome { get; set; }
}