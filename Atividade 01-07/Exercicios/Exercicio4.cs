using System;

namespace MeuProjeto.Exercicios
{
    public static class ContadorNumeros
    {
        public static void Executar()
        {
            int contadorPares = 0;
            int contadorImpares = 0;

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"Digite o {i}º número:");
                int numero = int.Parse(Console.ReadLine());

                if (EhPar(numero))
                    contadorPares++;
                else
                    contadorImpares++;
            }

            Console.WriteLine($"Números pares: {contadorPares}");
            Console.WriteLine($"Números ímpares: {contadorImpares}");
        }

        static bool EhPar(int numero)
        {
            return numero % 2 == 0;
        }
    }
}