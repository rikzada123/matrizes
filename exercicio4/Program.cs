using System;

class Program
{
    static void Main()
    {
        int[,] matriz = new int[5, 5];
        int i, j;

        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < 5; j++)
            {
                Console.Write("Digite o valor [ " + i + ", " + j + " ]: ");
                matriz[i, j] = int.Parse(Console.ReadLine()!);
            }
        }

        System.Console.WriteLine("========================================================");
        System.Console.WriteLine("MATRIZ 5X5");
        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < 5; j++)
            {
                Console.Write(" " + matriz[i, j] + " ");
            }
            Console.WriteLine();
        }

        System.Console.WriteLine("========================================================");
        Console.WriteLine("DIAGONAL PRICIPAL:");

        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < i; j++)
            {
                Console.Write("   ");
            }

            Console.WriteLine(matriz[i, i]);
        }

        System.Console.WriteLine("========================================================");
        Console.WriteLine("DIAGONAL SECUNDARIA: ");

        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < 4 - i; j++)
            {
                Console.Write("   ");
            }

            Console.WriteLine(matriz[i, j]);
        }
    }
}