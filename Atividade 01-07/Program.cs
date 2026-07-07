using System;
using MeuProjeto.Exercicios;

public class Program
{
    static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
        Console.WriteLine("1. VERIFICADOR DE NÚMEROS");
        Console.WriteLine("2. CALCULADORA DE MÉDIA");
        Console.WriteLine("3. TABUADA ");
        Console.WriteLine("4. CONTADOR DE NÚMEROS");
        Console.WriteLine("5. CALCULADORA DE FATORIAL");
        Console.WriteLine("6. SEQUÊNCIA DE FIBONACCI");
        Console.WriteLine("7. SISTEMA DE LOGIN");
        Console.WriteLine("8. CALCULADORA DE POTÊNCIA");
        Console.WriteLine("9. VALIDADOR DE NÚMERO PRIMO");
        Console.WriteLine("10. MENU DE OPERAÇÕES");
        Console.WriteLine("11. CONVERSOR DE TEMPERATURA");
        Console.WriteLine("0. SAIR");

        Console.Write("Escolha uma opção: ");
        int opcao = Convert.ToInt32(Console.ReadLine());

        switch (opcao)
        {
            case 1: VerificadorNumero.Executar(); break;
            case 2: Media.Executar(); break;
            case 3: Tabuada.Executar(); break;
            case 4: ContadorNumeros.Executar(); break;
            case 5: CalculadoraFatorial.Executar(); break;
            case 6: Fibonacci.Executar(); break;
            case 7: Login.Executar(); break;
            case 8: CalculadoraPotencia.Executar(); break;
            case 9: NumerosPrimos.Executar(); break;
            case 10: MenuOperacoes.Executar(); break;
            case 11: ConversorTemperatura.Executar(); break;
            case 0: continuar = false; break;
            default: Console.WriteLine("Opção inválida"); break;
        }
        if (continuar)
            {
                Console.WriteLine();
                Console.WriteLine("Pressione ENTER para voltar ao menu...");
                Console.ReadLine();
                Console.Clear();
            }
       } 
    }
}