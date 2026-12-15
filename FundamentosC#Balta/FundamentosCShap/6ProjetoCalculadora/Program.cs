
Menu();



Console.ReadKey();

static void Menu()
{
    Console.WriteLine("O que deseja fazer?");
    Console.WriteLine("1 - Soma:");
    Console.WriteLine("2 - Subtracação:");
    Console.WriteLine("3 - Divisão:");
    Console.WriteLine("4 - Multiplicação:");
    Console.WriteLine("5 - Sair");

    Console.WriteLine("--------");
    Console.WriteLine("Selesione uma opção: ");
    short resultado = short.Parse(Console.ReadLine());

    switch (resultado)
    {
        case 1: Soma();
            break;
        case 2: Subtracao();
            break;
        case 3: Divisao();
            break;
        case 4:Multiplicao();
            break;
        case 5:System.Environment.Exit(0);
            break;
        default: Menu();
            break;

           
     }

}

static void Soma()
{

    Console.WriteLine("Primeiro valor: ");
    float v1 = float.Parse(Console.ReadLine());
    Console.WriteLine(v1);
    Console.WriteLine("Segundo valor: ");
    float v2 = float.Parse(Console.ReadLine());

    Console.WriteLine("");

    float resultado = v1 + v2;
    Console.WriteLine("Resultado: " + resultado);
    Console.WriteLine($"Resultado: {resultado}");
    Console.WriteLine($"Resultado:  {v1 + v2}");
    Console.ReadKey();
    Menu();

}

static void Subtracao()
{
    Console.Clear();
    Console.WriteLine("Primeiro valor: ");
    float v1 = float.Parse(Console.ReadLine());
    Console.WriteLine("Segundo valor: ");
    float v2 = float.Parse(Console.ReadLine());

    Console.WriteLine("");
    float resultado = v1 - v2;
    Console.WriteLine($"O resultado da subtração é {resultado}");
    Console.ReadKey();
    Menu();

}
static void Divisao()
{
    Console.Clear();
    Console.WriteLine("Primeiro valor: ");
    float v1 = float.Parse(Console.ReadLine());
    Console.WriteLine("Segundo valor: ");
    float v2 = float.Parse(Console.ReadLine());

    Console.WriteLine("");
    float resultado = v1 / v2;
    Console.WriteLine($"O resultado da divisão é {resultado}");
    Console.ReadKey();
    Menu();
}

static void Multiplicao()
{
    Console.Clear();
    Console.WriteLine("Primeiro valor: ");
    float v1 = float.Parse(Console.ReadLine());
    Console.WriteLine("Segundo valor: ");
    float v2 = float.Parse(Console.ReadLine());

    Console.WriteLine("");
    float resultado = v1 * v2;
    Console.WriteLine($"O resultado da multiplicação é {resultado}");
    Console.ReadKey();
    Menu();
}