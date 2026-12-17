using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite uma palavra: ");
        string palavra = Console.ReadLine();

        string palavraLimpa = palavra.Replace(" ", "").ToLower();
        string palavraInvertida = "";

        for(int i = palavraLimpa.Length - 1; i>= 0; i--)
        {
            palavraInvertida += palavraLimpa[i];
        }

        if(palavraLimpa == palavraInvertida)
        {
            Console.WriteLine("A palavra é um palíndromo.");

        }else
        {
            Console.WriteLine("A palavra não é um palíndromo.");
        }

    }
}