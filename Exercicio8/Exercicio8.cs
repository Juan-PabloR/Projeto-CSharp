using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite uma palavra: ");
        string palavra = Console.ReadLine() ?? "";
        string palavraFormatada = palavra.ToLower().Replace(" ", "");
        string letrasVerificadas = "";

        for (int i = 0; i < palavraFormatada.Length; i++)
        {
            int contador = 0;
            if (!letrasVerificadas.Contains(palavraFormatada[i]))
            {
                contador = 0;
                for (int j = 0; j < palavraFormatada.Length; j++)
                {
                    if (palavraFormatada[i] == palavraFormatada[j])
                    {
                        contador++;
                    }
                }
                Console.WriteLine($"{palavraFormatada[i]}:{contador}");
                letrasVerificadas += palavraFormatada[i];
            }

        }


    }
}

