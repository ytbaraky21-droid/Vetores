using System;

class Program
{
    static void Main()
    {
      
        int[] vetor = { 1,2,3,4,5,6,7,8,9,10 };

        Console.WriteLine("Elementos pares do vetor:");

        
        foreach (int numero in vetor)
        {
            if (numero % 2 == 0)
            {
                Console.WriteLine(numero);
            }
        }
    }
}

