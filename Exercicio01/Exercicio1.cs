using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite uma palavra: ");
        string palavra = Console.ReadLine();

        for (int i = palavra.Length -1;  i >= 0 ; i--)
        {
            Console.Write(palavra[i]);
        } 
    }
}
