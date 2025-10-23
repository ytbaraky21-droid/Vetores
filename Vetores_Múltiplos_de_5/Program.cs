using System;

class Program
{
    static void Main()
    {
        int[] vetor = new int[20];
        int pares = 0;
        int multiplosDe5 = 0;

        Console.WriteLine("Digite 20 números inteiros positivos:");

        for (int i = 0; i < vetor.Length; i++)
        {
            int numero;

            // Garantir que o número seja positivo
            do
            {
                Console.Write($"Número {i + 1}: ");
                numero = int.Parse(Console.ReadLine());

                if (numero <= 0)
                {
                    Console.WriteLine("Por favor, digite um número inteiro positivo.");
                }

            } while (numero <= 0);

            vetor[i] = numero;

            // Verificar se é par
            if (numero % 2 == 0)
            {
                pares++;
            }

            // Verificar se é múltiplo de 5
            if (numero % 5 == 0)
            {
                multiplosDe5++;
            }
        }

        Console.WriteLine($"\nQuantidade de números pares: {pares}");
        Console.WriteLine($"Quantidade de múltiplos de 5: {multiplosDe5}");
    }
}
