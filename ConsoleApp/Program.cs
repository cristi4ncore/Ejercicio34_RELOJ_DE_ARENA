using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese orden de la matriz (impar): ");
        int n = int.Parse(Console.ReadLine());

        if (n % 2 == 0)
        {
            Console.WriteLine("El orden debe ser un número impar.");
            return;
        }

        int[,] matriz = new int[n, n];

       
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = i + j;
            }
        }

        
        Console.WriteLine("\nMATRIZ COMPLETA\n");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        
        Console.WriteLine("\nRELOJ DE ARENA\n");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                
                if (j >= i && j < n - i || j <= i && j >= n - i - 1)
                    Console.Write(matriz[i, j] + "\t");
                else
                    Console.Write("\t");
            }
            Console.WriteLine();
        }
    }
}
