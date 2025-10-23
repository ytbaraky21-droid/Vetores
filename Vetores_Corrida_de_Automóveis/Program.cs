using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite o número de voltas (N): ");
        int N = int.Parse(Console.ReadLine());

        double[] tempos = new double[N];
        double soma = 0;
        double melhorTempo = double.MaxValue;
        int voltaMelhorTempo = -1;

        // Leitura dos tempos
        for (int i = 0; i < tempos.Length; i++)
        {
            Console.Write($"Tempo da volta {i + 1} (em segundos): ");
            tempos[i] = double.Parse(Console.ReadLine());

            soma += tempos[i];

            if (tempos[i] < melhorTempo)
            {
                melhorTempo = tempos[i];
                voltaMelhorTempo = i + 1; // +1 para mostrar a volta em formato humano
            }
        }

        double tempoMedio = soma / tempos.Length;

        Console.WriteLine($"\nMelhor tempo: {melhorTempo} segundos");
        Console.WriteLine($"Tempo médio: {tempoMedio:F2} segundos");
        Console.WriteLine($"Volta do melhor tempo: {voltaMelhorTempo}");
    }
}
