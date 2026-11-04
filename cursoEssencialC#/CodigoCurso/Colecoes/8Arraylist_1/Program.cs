using System.Collections;

Console.WriteLine("### Arraylist ### \n");


ArrayList lista;
lista = new ArrayList();

// Exemplo de criação de Arraylist
ArrayList lista1 = new ArrayList();
var lista2 = new ArrayList();
ArrayList lista3 = new();


ArrayList lista4 = new ArrayList(5);
var lista5 = new ArrayList(5);
ArrayList lista6 = new(5);

ArrayList lista7 = new();

// Adicionando elementos na lista
lista7.Add("Paulo");
lista7.Add(4.5);
lista7.Add(5);
lista7.Add(true);
lista7.Add(" ");
lista7.Add(null);


// Inicializadores de objeto

var lista8 = new ArrayList() { "Paulo", 4.5,true, " " , null};



Console.ReadKey();