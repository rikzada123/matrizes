using System;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;

class Program
{
    static void Main()
    {
        string [] nome = new string [10];
        double [] preco = new double [10];
        int i;
        int contador = 1;
        int contador1 = 1;

        for(i = 0; i < 10; i++)
        {
            System.Console.Write(contador + "° produto: ");
            nome[i] = Console.ReadLine();
            contador++;

            System.Console.Write("Preço do " + contador1 + "° produto: ");
            preco[i] = double.Parse(Console.ReadLine());
            contador1++;
        }

        System.Console.WriteLine(" ");

        Console.Write("Digite o valor maximo: ");
        double valor = double.Parse(Console.ReadLine());

        for(i = 0; i < 10; i++)
        {
            if(valor >= preco[i])
            {
                Console.WriteLine(nome[i] + " - R$" + preco[i]);
            }
        }
    }
}