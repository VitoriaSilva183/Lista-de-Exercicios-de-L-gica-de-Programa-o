using System;

namespace MeuProjeto.Exercicios
{
    public static class VerificadorNumero
    {
        public static void Executar()
        {
            Console.WriteLine("Digite um numero:");
            int num = int.Parse(Console.ReadLine());

            if (num > 0)
                Console.WriteLine($"O número {num} é POSITIVO");
            else if (num < 0)
                Console.WriteLine($"O número {num} é NEGATIVO");
            else
                Console.WriteLine("O número digitado é ZERO");
        }
    }
}