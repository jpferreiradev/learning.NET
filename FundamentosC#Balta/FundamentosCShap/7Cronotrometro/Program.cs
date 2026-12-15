
Menu();
//Star();

Console.ReadKey();

static void Menu()
{
    Console.Clear();
    Console.WriteLine("S = Segundo: ");
    Console.WriteLine("M = Minuto: ");
    Console.WriteLine("0 = Sair: ");
    Console.WriteLine("Quanto tempo deseja contar?");

    string data = Console.ReadLine().ToLower();
    char tipo = char.Parse(data.Substring(data.Length -1, 1)); // Pegar o ultimo caracter que o usuario digitou
    int time = int.Parse(data.Substring(0, data.Length - 1));
    int multi = 1;


    if (tipo == 'm')
        multi = 60;

    if (time == 0)
        System.Environment.Exit(0);
    
    PreStar(time * multi);
}

static void PreStar(int time)
{
    Console.Clear();
    Console.WriteLine("Preparado....");
    Thread.Sleep(1000);
    Console.WriteLine("Set...");
    Thread.Sleep(1000);
    Console.WriteLine("Goo!....");
    Thread.Sleep(2500);

    Star(time);
}
static void Star(int time)
{
    
    int tempoAtual = 0;
    
    while(tempoAtual != time)
    {
        Console.Clear();
        tempoAtual++;
        Console.WriteLine(tempoAtual);
        Thread.Sleep(1000); // Faz "dormir" por 1 segundo
    }
    Console.Clear();
    Console.WriteLine("Cronometro finalizado!");
    Thread.Sleep(2500);
    Menu();

}

