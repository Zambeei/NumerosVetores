using System;

public class vetorComFor
{
    public static void Main()
    {
        int[] numeros = {10, 20, 30};
        int posicao = 2;

// Ler a varíavel, pela posição
        Console.WriteLine($" Direto na Posiçâo [{posicao}] esta o valor: {numeros[1]}");
// Ler a varíavel começando pelo 1 ( colocando o 1 ao invés posição )

        Console.WriteLine("\n Usando For: ");

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine($"Posição [{i}] tem o valor: {numeros[i]}");
        }
    }
}