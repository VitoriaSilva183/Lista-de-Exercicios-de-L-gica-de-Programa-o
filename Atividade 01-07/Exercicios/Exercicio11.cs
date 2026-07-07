using System;

namespace MeuProjeto.Exercicios
{
    public static class ConversorTemperatura
    {
        public static void Executar()
        {
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("=== CONVERSOR DE TEMPERATURA ===");
                Console.WriteLine("1 - Celsius para Fahrenheit");
                Console.WriteLine("2 - Celsius para Kelvin");
                Console.WriteLine("3 - Fahrenheit para Celsius");
                Console.WriteLine("4 - Fahrenheit para Kelvin");
                Console.WriteLine("5 - Kelvin para Celsius");
                Console.WriteLine("6 - Kelvin para Fahrenheit");
                Console.WriteLine("7 - Sair");
                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());

                if (opcao == 7)
                {
                    continuar = false;
                    continue;
                }

                Console.Write("Temperatura: ");
                double valor = double.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.WriteLine($"Resultado: {valor}°C = {CelsiusParaFahrenheit(valor)}°F");
                        break;
                    case 2:
                        Console.WriteLine($"Resultado: {valor}°C = {CelsiusParaKelvin(valor)}K");
                        break;
                    case 3:
                        Console.WriteLine($"Resultado: {valor}°F = {FahrenheitParaCelsius(valor)}°C");
                        break;
                    case 4:
                        Console.WriteLine($"Resultado: {valor}°F = {FahrenheitParaKelvin(valor)}K");
                        break;
                    case 5:
                        if (valor < -273.15)
                            Console.WriteLine("Erro: temperatura em Kelvin não pode ser negativa.");
                        else
                            Console.WriteLine($"Resultado: {valor}K = {KelvinParaCelsius(valor)}°C");
                        break;
                    case 6:
                        if (valor < -273.15)
                            Console.WriteLine("Erro: temperatura em Kelvin não pode ser negativa.");
                        else
                            Console.WriteLine($"Resultado: {valor}K = {KelvinParaFahrenheit(valor)}°F");
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static double CelsiusParaFahrenheit(double c) => c * 9 / 5 + 32;
        static double CelsiusParaKelvin(double c) => c + 273.15;
        static double FahrenheitParaCelsius(double f) => (f - 32) * 5 / 9;
        static double FahrenheitParaKelvin(double f) => CelsiusParaKelvin(FahrenheitParaCelsius(f));
        static double KelvinParaCelsius(double k) => k - 273.15;
        static double KelvinParaFahrenheit(double k) => CelsiusParaFahrenheit(KelvinParaCelsius(k));
    }
}