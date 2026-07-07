using System;

namespace MeuProjeto.Exercicios
{
    public static class MenuOperacoes
    {
        public static void Executar()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1 - Soma");
                Console.WriteLine("2 - Subtração");
                Console.WriteLine("3 - Multiplicação");
                Console.WriteLine("4 - Divisão");
                Console.WriteLine("5 - Sair");
                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());

                if (opcao == 5)
                {
                    continuar = false;
                    continue;
                }

                Console.Write("Operando 1: ");
                double op1 = double.Parse(Console.ReadLine());

                Console.Write("Operando 2: ");
                double op2 = double.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine($"Resultado: {op1} + {op2} = {Somar(op1, op2)}");
                        break;
                    case 2:
                        Console.WriteLine($"Resultado: {op1} - {op2} = {Subtrair(op1, op2)}");
                        break;
                    case 3:
                        Console.WriteLine($"Resultado: {op1} * {op2} = {Multiplicar(op1, op2)}");
                        break;
                    case 4:
                        if (op2 == 0)
                            Console.WriteLine("Erro: divisão por zero não é permitida.");
                        else
                            Console.WriteLine($"Resultado: {op1} / {op2} = {Dividir(op1, op2)}");
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static double Somar(double a, double b) => a + b;
        static double Subtrair(double a, double b) => a - b;
        static double Multiplicar(double a, double b) => a * b;
        static double Dividir(double a, double b) => a / b;
    }
}