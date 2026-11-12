using _17Indexers;

Console.WriteLine("\n### Exemplo indexiador ###");


Time time = new Time();

// Aqui está usando GET -> Atribuir valores
time[1] = "Santos sempre santos!";
time[3] = "Porco imundo";
time[5] = "Galinha preta!";
time[7] = "Vasco";
time[-1] = "FlaCU";
time[1000] = "Bahia";


// Aqui está usando SET = Obtendo os valores 

string valor1 = time[1];
string valor2 = time[3];
string valor3 = time[5];
string valor4= time[7];
string valor5 = time[-1];
string valor6 = time[1000];

// Exibir, o que tem erro está fora da lógica aplicada
Console.WriteLine(valor1);
Console.WriteLine(valor2);
Console.WriteLine(valor3);
Console.WriteLine(valor4);
Console.WriteLine(valor5);
Console.WriteLine(valor6);
    

    
// Indexadores, eles são usados para fornecer uma sintaxe que permite acessar usando um indice os itens de um objeto, que no exemplo seria o Objeto da classe time, que representa uma coleção
    


Console.ReadKey();

// Lembre-se da logica do intelisense