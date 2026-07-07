using System;

namespace MeuProjeto.Exercicios
{
    public static class Fibonacci
    {
        public static void Executar()
        {
            Console.WriteLine("Digite a qauntidade de termos da sequência de Fibonacci:");
              int quantidade = int.Parse(Console.ReadLine());

            int primeiroTermo = 0; 
            int segundoTermo = 1;

            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine(primeiroTermo+"");

                int proximoTermo = primeiroTermo + segundoTermo;
                primeiroTermo = segundoTermo;
                segundoTermo = proximoTermo;

            }

        }
    }
}