using System;

class Program
{
    static void Main()
    {
        string[] nomes = new string[10];
        double[,] notas = new double[10, 3];
        double[] medias = new double[10];

        int i, j;

        for (i = 0; i < 10; i++)
        {
            Console.Write("Digite o nome do " + (i + 1) + "° aluno: ");
            nomes[i] = Console.ReadLine()!;

            double soma = 0;

            for (j = 0; j < 3; j++)
            {
                Console.Write("Digite a " + (j + 1) + "ª nota: ");
                notas[i, j] = double.Parse(Console.ReadLine()!);

                soma += notas[i, j];
            }

            medias[i] = soma / 3;
            Console.WriteLine();
        }

        Console.WriteLine("            RESULTADO");

        for (i = 0; i < 10; i++)
        {
            if (medias[i] >= 7)
                Console.ForegroundColor = ConsoleColor.Blue;
            else
                Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Aluno: " + nomes[i]);

            Console.Write("Notas: ");
            for (j = 0; j < 3; j++)
            {
                Console.Write(notas[i, j] + " ");
            }

            Console.WriteLine("Média: " + medias[i].ToString("F10"));

            if (medias[i] >= 7)
                Console.WriteLine("Aprovado");
            else
                Console.WriteLine("Reprovado");

            Console.WriteLine("------------------------------------");

            Console.ResetColor(); 
        }
    }
}