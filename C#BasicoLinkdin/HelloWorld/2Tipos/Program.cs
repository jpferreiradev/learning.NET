using System.Text;

Console.WriteLine("Tipos de variaveis ");

// Atribuição explicita

int i = 10;
float f = 10.9f;
double d = 20.9d;
decimal c = 30.9m;
bool b = true;
bool b2 = false;
char c2 = 'A';
string s = "JP";

// Atribuição implicita

var cidade = "Aracaju";
var idade = 30;

idade = 55;

// Constantes, não se altera o conteudo de uma constante

const string pais = "Brasil";

//pais = "USA";


// Conversão de tipos 

f = idade; // conversao implicita
f = (float) c; // conversao explicita