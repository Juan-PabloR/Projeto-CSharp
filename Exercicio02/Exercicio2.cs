using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite uma palavra: ");
        string palavra = Console.ReadLine();
        int vogais = 0;
        int consoantes = 0;

        for (int i = 0; i < palavra.Length; i++)
        {
            char letra = palavra[i];
            letra = char.ToLower(letra);

            if (letra== 'a' || letra == 'e' || letra == 'i' || letra =='o' || letra == 'u')
        {
            
            vogais++;
        }
        else if (char.IsLetter(letra))
            {
                consoantes++;
            }
        }

        Console.WriteLine("Número de Vogais: " + vogais);
        Console.WriteLine("Número de Consoantes: " + consoantes);
    }
}

