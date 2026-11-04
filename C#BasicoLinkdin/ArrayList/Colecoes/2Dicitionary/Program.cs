Console.WriteLine(" ### Ditionary ### \n ");


Dictionary<int, string> estados = new Dictionary<int, string>();

estados.Add(1, "SP");
estados.Add(2, "SE");
estados.Add(3, "PE");

// Aqui ele vai verificar se a chave já existe ou não;
if (!estados.ContainsKey(4))
{
    estados.Add(4, "MG");
}

// Usando o forEach, nos podemos interar só as chaves ou só os valores

//foreach (string estado in estados.Values)
//{
//    Console.WriteLine(estado);
//}

// Recuperando elemento, o indice

string est = null;

// Estudar essa:
if(estados.TryGetValue(3, out est))
{
    Console.WriteLine(est);
}

Console.ReadKey();
