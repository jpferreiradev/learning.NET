Console.WriteLine("### Tipo de coleção Stack ### \n ");


Stack<string> lista = new Stack<string>();

lista.Push("Olá");
lista.Push("pessoal");
lista.Push("do Linkdin");


foreach (string palavra in lista)
{
    Console.WriteLine(palavra); // Começou pelo ultimo elemento até o primeiro;
}

// Remover um elemeento da lista
Console.WriteLine(" ------ ");
Console.WriteLine(lista.Pop());

Console.WriteLine(" -------------");
foreach (string palavra in lista)
{
   
    Console.WriteLine(palavra); 
}


Console.WriteLine("-----");
// verificar o primeiro elemento da lista
Console.WriteLine(lista.Peek());

// Verificar quantos elementos temos na lista

Console.WriteLine("Quantidade:" + lista.Count());


// Lembre-se Queue( conceito de fila - FIFO )
// Stack conceito Pilha - Conceito de LIFO
Console.ReadKey();
