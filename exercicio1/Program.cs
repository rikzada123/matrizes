using System;

class Program
{
    static void Main()
    {
        int [] vet = new int [15];
        int i;
        int contador = 1;

        for(i = 0; i < 15; i++)
        {
            Console.Write("Digite o " + contador + "° numero: ");
            vet[i] = int.Parse(Console.ReadLine()!);
            contador++;
        }

        System.Console.WriteLine("Numeros nas posições pares: ");

        for(i = 0; i < 15; i++)
        {
            if(i % 2 == 0)
            {
                Console.Write(++vet[i] + " ");
            }
        }
    }
}