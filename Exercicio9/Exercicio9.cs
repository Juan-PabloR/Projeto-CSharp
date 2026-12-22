using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 1, 2, 2, 3, 4, 4, 4, 5, 1 };
        List<int> numerosUnicos = new List<int>();

        for (int i = 0; i < numeros.Length; i++)
        {
            if (!numerosUnicos.Contains(numeros[i]))
            {
                numerosUnicos.Add(numeros[i]);
            }
        }
        int contador = 0;
        foreach (int numero in numerosUnicos)
        {
            if (contador > 0)
            {
                Console.Write(", ");
            }
            Console.Write(numero);
            contador++;
        }
    }
}