using System;

public class vetorRecebendoValor
{
    public static void Main()
    {
        int[]  numeros = new int [3];

        for ( int i =0; i < numeros.Length; i++)
        {
            Console.Write($" Digite o valor da posição [{i}]: ");
            numeros [i] = int.Parse(Console.ReadLine());

            Console.WriteLine($" Posição [{i}] = {numeros[i]}");
        }
    }
}