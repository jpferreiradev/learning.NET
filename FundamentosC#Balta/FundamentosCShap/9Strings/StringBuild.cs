using System.Text;

public class StringBuild
{
    public static void Executar()
    {
        var texto = new StringBuilder(); // Ele não é um texto, ele é uma StringBuilder
        texto.Append("Este texto é um teste");
        texto.Append("é um teste");
        texto.Append(" Esseteste");
        texto.Append("Este texto é um teste");

        texto.ToString();
        Console.WriteLine(texto); // WriteLine convert para string



    }

}