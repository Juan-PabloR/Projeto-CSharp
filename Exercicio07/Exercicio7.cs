using System;

class Program
{
    static void Main(string[] args)
    {
        int soma = 0;
        int[,] matriz = new int[3, 3]
        {
            {1, 2, 3},
            {4, 5, 6},
            {7, 8, 9}
        };

        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            for (int j = 0; j < matriz.GetLength(1); j++)
            {
                Console.Write(matriz[i, j]);
            }
            Console.WriteLine();
        }

        for (int i = 0; i < matriz.GetLength(0); i++)
        {
            soma += matriz[i, i];
        }
        Console.WriteLine(" A soma dos elementos da diagonal principal é: " + soma);
    }

}
