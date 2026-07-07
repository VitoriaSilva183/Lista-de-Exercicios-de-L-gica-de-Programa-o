using System;

namespace MeuProjeto.Exercicios
{
    public static class CalculadoraPotencia
    {
        public static void Executar()
        {
            Console.Write("Base: ");
            int baseNum = int.Parse(Console.ReadLine());

            Console.Write("Expoente: ");
            int expoente = int.Parse(Console.ReadLine());

            long resultado = CalcularPotencia(baseNum, expoente);

            Console.WriteLine($"Resultado: {baseNum}^{expoente} = {resultado}");
        }

        static long CalcularPotencia(int baseNum, int expoente)
        {
            long resultado = 1;

            for (int i = 0; i < expoente; i++)
            {
                resultado = resultado * baseNum;
            }

            return resultado;
        }
    }
}