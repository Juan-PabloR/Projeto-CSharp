using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 1, 4, 7, 10, 13, 16, 21, 24 };
        List<int> pares = new List<int>();

        for(int i = 0; i < numeros.Length; i++)
        {
           if (numeros[i] % 2 == 0)
            {
                pares.Add(numeros[i]);
            }
        }
        Console.WriteLine(string.Join(", ", pares));
    }
}
