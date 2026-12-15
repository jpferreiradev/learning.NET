

Produto mouse = new Produto(1, "Mouse gamer", 299.97,ETipoProduto.Produto);
var manutencaoEletrica = new Produto(2, "Manutenção elétrica residencial", 500, ETipoProduto.Servico);

//var mouse = new Produto(1,"Mouse gamer",299.97);

mouse.Id = 55;

Console.WriteLine(mouse.Id);
Console.WriteLine(mouse.Nome);
Console.WriteLine(mouse.Preco);
Console.WriteLine(mouse.Tipo);
Console.WriteLine((int) mouse.Tipo); // Conversao explicita para o enum -> Int


Console.ReadKey();


 

struct Produto
{
    public Produto(int id, string nome, double preco,ETipoProduto tipo)
    {
        Id = id;
        Nome = nome;
        Preco = preco;
        Tipo = tipo;
    }

    public int Id;
    public string Nome;
    public double Preco;
    public ETipoProduto Tipo;

    public double PrecoEmDolar(double dolar)
    {
        return Preco * dolar;

        // Preco - Propriedade
        // dolar - Parametro
    }


   
}


enum ETipoProduto
{
    Produto = 1,
    Servico = 2

}
