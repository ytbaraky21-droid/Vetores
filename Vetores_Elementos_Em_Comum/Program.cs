using System;

class Program
{
    static void Main()
    {
        int[] A = new int[5];
        int[] B = new int[8];
        int[] comuns = new int[13]; // Máximo possível de elementos comuns (5 + 8)
        int contador = 0;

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

        // Verificar elementos comuns sem repetição
        for (int i = 0; i < A.Length; i++)
        {
            for (int j = 0; j < B.Length; j++)
            {
                if (A[i] == B[j])
                {
                    // Verifica se já foi adicionado
                    bool jaExiste = false;
                    for (int k = 0; k < contador; k++)
                    {
                        if (comuns[k] == A[i])
                        {
                            jaExiste = true;
                            break;
                        }
                    }

                    if (!jaExiste)
                    {
                        comuns[contador] = A[i];
                        contador++;
                    }
                }
            }
        }

        Console.WriteLine("\nElementos comuns aos dois vetores (sem repetição):");
        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine(comuns[i]);
        }
    }
}
