using System;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 12, 5, 8, 20, 3, 15, 7, 10, 18, 2 };
        int maior = numeros[0];
        int menor = numeros[0];
        int soma = 0;
        double media =0;

        for (int i = 0; i < numeros.Length; i++)
        {
            if (numeros[i] > maior)
            {
                maior = numeros[i];
            }
            if (numeros[i] < menor)
            {
                menor = numeros[i];
            }
             soma += numeros[i];
        }
        media = (double)soma / numeros.Length;
        Console.WriteLine("Maior número: " + maior);
        Console.WriteLine("Menor número: " + menor);
        Console.WriteLine("A média dos números é: " + media);

    }
}