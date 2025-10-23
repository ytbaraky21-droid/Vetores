using System;

class Program
{
    static void Main()
    {
        // Vetores A e B
        int[] A = new int[5];
        int[] B = new int[8];

        Console.WriteLine("Digite 5 elementos para o vetor A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"A[{i}]: ");
            A[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nDigite 8 elementos para o vetor B:");
        for (int i = 0; i < B.Length; i++)
        {
            Console.Write($"B[{i}]: ");
            B[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nElementos comuns aos dois vetores:");

        // Verificar elementos comuns
        for (int i = 0; i < A.Length; i++)
        {
            for (int j = 0; j < B.Length; j++)
            {
                if (A[i] == B[j])
                {
                    Console.WriteLine(A[i]);
                    break; // Evita repetição se houver múltiplas ocorrências
                }
            }
        }
    }
}
