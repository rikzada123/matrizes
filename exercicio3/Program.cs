using System;
class Program
{
    static void Main()
    {
        int [,] vet = new int [3, 5];
        int i, j;

        for(i = 0; i < 3; i++)
        {
            for(j = 0; j < 5; j++)
            {
                Console.Write("Digite o valor da posição [ " + i + ", " + j + " ]: ");
                vet[i, j] = int.Parse(Console.ReadLine());   
            }
        }

        for (i = 0; i < 3; i++)
        {
            int soma = 0;

            for(j = 0; j < 5; j++)
            {
                soma += vet[i, j];
            }

             Console.WriteLine("Linha " + i + ": " + soma);
        }
    }
}