Console.WriteLine("### Coleção List<> ### \n");


// Declarar uma coleção do tipo List<T>

List<string> lista;
lista = new List<string>();


// 3 formas de se criar uma List<>
List<int> lista1 = new List<int>(); // lista de int
var lista2 = new List<float>();  // lista de float
List<double> lista3 = new(); // lista de double

// incluir elementos

List<string> nomes = new();

nomes.Add("Paulo");
nomes.Add("Maria");

// Inicializador de coleção
var lista4 = new List<string>()
{
    "Paulo", "Maria","Bia","Pedro"
};




Console.ReadKey();