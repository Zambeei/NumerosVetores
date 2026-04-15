using System;

class Program
{
    static void Main()
    {
        int [] numeros = new int [3];

        Console.Write(" Digite o 1° número: ");
        numeros [0] = int.Parse(Console.ReadLine());

        Console.Write(" Digite o 2° número: ");
        numeros [1] = int.Parse(Console.ReadLine());

        Console.Write(" Digite o 3° número: ");
        numeros [2] = int.Parse(Console.ReadLine());

// colocar apenas a variavel[repetição vetor], escrever posição[vetor] variavel[repetiçãovetor] interpolando.

        Console.WriteLine("\nValor digitados: ");
        Console.WriteLine($" Posição [0]: numeros[0]");
        Console.WriteLine(numeros[1]);
        Console.WriteLine($" Posição [2]:numeros[2]");
    }
}
