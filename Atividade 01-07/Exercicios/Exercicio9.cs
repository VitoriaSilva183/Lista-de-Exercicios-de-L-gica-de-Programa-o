using System;

namespace MeuProjeto.Exercicios
{
    public static class NumerosPrimos
    {
        public static void Executar()
        {
            Console.Write("Início do intervalo: ");
            int inicio = int.Parse(Console.ReadLine());

            Console.Write("Fim do intervalo: ");
            int fim = int.Parse(Console.ReadLine());

            ExibirPrimos(inicio, fim);
        }

        static bool EhPrimo(int numero)
        {
            if (numero < 2)
                return false;

            for (int i = 2; i * i <= numero; i++)
            {
                if (numero % i == 0)
                    return false;
            }

            return true;
        }

        static void ExibirPrimos(int inicio, int fim)
        {
            int total = 0;

            Console.WriteLine($"Números primos entre {inicio} e {fim}:");

            for (int numero = inicio; numero <= fim; numero++)
            {
                if (EhPrimo(numero))
                {
                    Console.Write(numero + " ");
                    total++;
                }
            }

            Console.WriteLine();
            Console.WriteLine($"Total de primos encontrados: {total}");
        }
    }
}