using System;

class Program
{
    static void Main(string[] args)
    {
        string[] nomes = { "Ana", "Bruno", "Carlos", "Daniela", "Eduardo", "Fernanda" };
        bool encontrado = false;
        int indiceEncontrado = -1;
        Console.WriteLine("Digite um nome: ");
        string nome = Console.ReadLine();

        for (int i = 0; i < nomes.Length; i++)
        {
            if (nome.Equals(nomes[i], StringComparison.OrdinalIgnoreCase))
            {
                encontrado = true;
                indiceEncontrado = i;
            }
        }
        if (encontrado)
        {
            Console.WriteLine($"O nome {nome} foi encontrado no índece {indiceEncontrado}.");
        }
        else
        {
            Console.WriteLine($"O nome {nome} não foi encontrado.");
        }
    }
}


