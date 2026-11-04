using System.Collections;

Console.WriteLine(" ### Arraylisty 3 ### - Remover itens da lista");


var lista = new ArrayList() {"Ana",5,true," ",null,1.1,"Zé",3,9,0 };


// remover uma instancia

lista.Remove(null);

// remover um indice especifico 

lista.RemoveAt(4);

// remover mais de um elemento

lista.RemoveRange(0, 2); // indice 0 ao 2

Console.ReadKey();
