using System;

class Program
{
    static void Main()
    {
        // Vetor de inteiros
        int[] vetor = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 13, 15, 17 };

        Console.WriteLine("Números primos no vetor:");

        foreach (int numero in vetor)
        {
            if (EhPrimo(numero))
            {
                Console.WriteLine(numero);
            }
        }
    }

    // Função para verificar se um número é primo
    static bool EhPrimo(int n)
    {
        if (n < 2)
            return false;

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}
