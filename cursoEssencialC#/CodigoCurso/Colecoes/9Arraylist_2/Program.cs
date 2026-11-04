using System.Collections;

Console.WriteLine("## Arraylist 2 ### \n");


//var lista = new ArrayList() { "Maria", 5, true, " ", null };
//                           // 0         1 2 3 4 
//lista.Add(3.5);

//lista.Insert(2, "Paulo");


// Adicionando uma coleção de elementos ao arraylist

var lista = new ArrayList() { "Maria", 5, true };

int[] array1 = { 1, 2, 3, }; // Incluir essa coleção no lista

lista.AddRange(array1);

lista.InsertRange(2, array1);








Console.ReadKey();
