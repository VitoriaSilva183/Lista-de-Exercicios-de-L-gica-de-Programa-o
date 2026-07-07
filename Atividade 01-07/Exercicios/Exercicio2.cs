using System;

namespace MeuProjeto.Exercicios
{
    public static class Media
    {
        public static void Executar()
        {
            Console.WriteLine("Digite a primeira nota:");
            int nota1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a segunda nota:"); 
            int nota2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a terceira nota:");   
            int nota3 = int.Parse(Console.ReadLine());

            double media = (nota1 + nota2 + nota3) / 3;

            if (media >= 7)
                {
                    Console.WriteLine("Aprovado");
                }   
                else if (media == 5 || media <= 6.9)
                {
                    Console.WriteLine("Recuperação");
                } 
                else
                {
                    Console.WriteLine("Reprovado");
                }
                
        }
    }
}