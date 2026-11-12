using System.Collections;

Console.WriteLine(" ### Boxing/ Unboxing -ArrayList vs List");


ArrayList lista = new ArrayList();
lista.Add(3); //boxing
lista.Add(4); // boxing 

// recuperar valor
var elemento = lista[0]; // unboxing
int numero = (int)lista[1]; // unboxbing 

List<int> listaDois = new List<int>();

listaDois.Add(3); // sem boxing 
listaDois.Add(105); // sem boxing 

// recuperar valor
var elementoList = listaDois[0]; // sem unboxing 
int item = listaDois[1]; // sem unboxing



Console.ReadKey();
