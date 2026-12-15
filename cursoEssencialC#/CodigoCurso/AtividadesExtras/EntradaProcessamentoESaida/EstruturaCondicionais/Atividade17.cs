public class Atividade17
{
   
    public static void Executar()
    {

        int A, B, C;

        Console.Write("Informe o valor A: ");
        A = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor B: ");
        B = Convert.ToInt32(Console.ReadLine());
        Console.Write("Informe o valor C: ");
        C = Convert.ToInt32(Console.ReadLine());

        if(A == B && A == C)
        {
            Console.WriteLine("Triângulo equilatero");
        }    
        else if(A == B && A != C)
        {
            Console.WriteLine("Triângulo  Isosceles");
        }
        else
        {
            Console.WriteLine("Triângulo  escaleno");
        }
    }
        
        
       
    
}


/*
 
 Escreva um programa que leia três valores para os lados de um triângulo (variáveis A, B e C). Verificar se cada
lado é menor que a soma dos outros dois lados. Se sim, saber de A==B e se B==C, sendo verdade o triângulo é
eqüilátero; Se não, verificar de A==B ou se A==C ou se B==C, sendo verdade o triângulo é isósceles; e caso
contrário, o triângulo será escaleno. Caso os lados fornecidos não caracterizarem um triângulo, avisar a
ocorrência.
 
triangulo equilatero = todos lados iguais
triangulo isosceles = dois lados iguais e um diferente
triangulo escaleno = todos os lados diferentes


 */