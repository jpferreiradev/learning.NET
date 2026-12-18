

var arr = new int[3];


try
{
    //for (int i = 0; i < 10; i++)
    //{
    //    Console.WriteLine(arr[i]);
    //}

    Cadastrar("wdwdwwwfw");
    // Cadastrar(""); -> Texto vazio
}
catch( IndexOutOfRangeException ex)
{
    Console.WriteLine(ex.InnerException);
    Console.WriteLine(ex.Message);
    Console.WriteLine("Não encontrei o indice na lista");
}
catch(ArgumentNullException ex)
{
    Console.WriteLine(ex.InnerException);
    Console.WriteLine(ex.Message);
    Console.WriteLine("Falha ao cadastrar o texto!");
}
catch (MinhaException ex)
{
    Console.WriteLine(ex.InnerException);
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.QuandoAconteceu);
    Console.WriteLine("Exceção customizada");
}

catch (Exception ex)
{
    Console.WriteLine(ex.InnerException);
    Console.WriteLine(ex.Message);
    Console.WriteLine("Ops, algo deu errado!");

}
finally
{
    Console.WriteLine("Chegou ao fim!");
}

static void Cadastrar(string texto) // Exemplo de disparar exceções
{
    if (string.IsNullOrEmpty(texto)) // Se a string está vazia ou nula
    {
        throw new MinhaException(DateTime.Now);
    }
}





Console.ReadKey();

// Criando a sua exceção
public class MinhaException : Exception
{
    public MinhaException(DateTime data)
    {
        QuandoAconteceu = data;
    }
    
    public DateTime QuandoAconteceu { get; set; }
}