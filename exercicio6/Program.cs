using System;

class Program
{
    static void Main()
    {
        char[,] tab = new char[3, 3];
        int i, j;

        for (i = 0; i < 3; i++)
        {
            for (j = 0; j < 3; j++)
            {
                tab[i, j] = '*';
            }
        }

        int contador = 0;
        bool ganhou = false;

        while (contador < 9 && !ganhou)
        {

            for (i = 0; i < 3; i++)
            {
                for (j = 0; j < 3; j++)
                {
                    Console.Write(" " + tab[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            char simbolo;
            if (contador % 2 == 0)
            {
                Console.WriteLine("Jogador 1 (X)");
                simbolo = 'X';
            }
            else
            {
                Console.WriteLine("Jogador 2 (O)");
                simbolo = 'O';
            }

            Console.Write("Linha (0-2): ");
            i = int.Parse(Console.ReadLine()!);

            Console.Write("Coluna (0-2): ");
            j = int.Parse(Console.ReadLine()!);

            if (tab[i, j] == '*')
            {
                tab[i, j] = simbolo;
                contador++;

                if (
                    (tab[i, 0] == simbolo && tab[i, 1] == simbolo && tab[i, 2] == simbolo) ||
                    
                    (tab[0, j] == simbolo && tab[1, j] == simbolo && tab[2, j] == simbolo) ||
                    
                    (tab[0, 0] == simbolo && tab[1, 1] == simbolo && tab[2, 2] == simbolo) ||
                    
                    (tab[0, 2] == simbolo && tab[1, 1] == simbolo && tab[2, 0] == simbolo)
                   )
                {
                    ganhou = true;

                    Console.Clear();
                    for (int x = 0; x < 3; x++)
                    {
                        for (int y = 0; y < 3; y++)
                        {
                            Console.Write(" " + tab[x, y] + " ");
                        }
                        Console.WriteLine();
                    }

                    Console.WriteLine("Jogador venceu!");
                }
            }
            else
            {
                Console.WriteLine("Posição ocupada!");
                Console.ReadKey();
            }
        }

        if (!ganhou)
        {
            Console.WriteLine("Deu velha! (Empate)");
        }
    }
}