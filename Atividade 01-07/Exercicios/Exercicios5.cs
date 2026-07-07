using System;

namespace MeuProjeto.Exercicios
{
    public static class CalculadoraFatorial
    {
        public static void Executar()
        {
            Console.WriteLine("Digite um número:");
            int n = int.Parse(Console.ReadLine());

            //long é usado para guardar números maiores
            long resultado = CalcularFatorial(n);
            Console.WriteLine($"O fatorial de {n} é {resultado}");
        }

        static long CalcularFatorial(int n)
        {
            long resultado = 1;
            for(int i = 1; i <= n; i++)
            {
                resultado = resultado * i;
            }
            return resultado;
        }
    }
}