
var gato = new Gato() { Nome = "bichano" };

gato.ExibiNome();

var cao = new Cachorro() { Nome = "pipoca" };
cao.ExibiNome();




Console.ReadKey();

// classe base
class Animal
{
    public string? Nome {  get; set; }
    public virtual void ExibiNome() // Aqui indica que ele vai ser rescrito ou estendido
    {
        Console.WriteLine($"\n Meu nome é {Nome}");
    }
}

// classe derivada
class Gato : Animal 
{
    public override void ExibiNome() // Aqui você está sobreescrevendo esse método
    {
        Console.WriteLine($"\n Eu sou um gato. Meu nome é : {Nome}");
    }

}

class Cachorro : Animal
{

}