


Produto mouse = new Produto(1,"Mouse gamer",299.97);
//var mouse = new Produto(1,"Mouse gamer",299.97);

mouse.Id = 55;

Console.WriteLine(mouse.Id);
Console.WriteLine(mouse.Nome);
Console.WriteLine(mouse.Preco);


Console.ReadKey();

struct Produto
{
    public Produto(int id, string nome,double preco)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
    }
    
    public int Id;
    public string Nome;
    public double Preco;

    public double PrecoEmDolar(double dolar)
    {
        return Preco * dolar;

        // Preco - Propriedade
        // dolar - Parametro
    }
}