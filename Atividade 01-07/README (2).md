# Atividade 01-07 — Exercícios em C#

Projeto console em C# com uma coletânea de exercícios de lógica de programação, organizados em um menu interativo. Cada exercício foi implementado como uma classe estática independente, seguindo o princípio de responsabilidade única e boas práticas de Clean Code (DRY, nomes descritivos, separação entre lógica e entrada/saída).

## 📋 Índice de Exercícios

| Nº | Exercício | Descrição |
|----|-----------|-----------|
| 1 | Verificador de Números | Verifica se um número é positivo, negativo ou zero |
| 2 | Calculadora de Média | Calcula a média de 3 notas e informa a situação (Aprovado/Recuperação/Reprovado) |
| 3 | Tabuada | Exibe a tabuada de 1 a 10 de um número informado |
| 4 | Contador de Números Pares e Ímpares | Lê 10 números e conta quantos são pares e ímpares |
| 5 | Calculadora de Fatorial | Calcula o fatorial de um número usando laço de repetição |
| 6 | Sequência de Fibonacci | Exibe os N primeiros termos da sequência de Fibonacci |
| 7 | Sistema de Login com Tentativas | Simula um login com no máximo 3 tentativas |
| 8 | Calculadora de Potência | Calcula potência usando apenas multiplicações repetidas |
| 9 | Validador de Número Primo | Verifica números primos em um intervalo definido pelo usuário |
| 10 | Menu de Operações Matemáticas | Soma, subtração, multiplicação e divisão em um submenu |
| 11 | Conversor de Temperatura | Converte entre Celsius, Fahrenheit e Kelvin |

## 🗂️ Estrutura do Projeto

```
Atividade 01-07/
├── Program.cs                  # Menu principal e switch de navegação
└── Exercicios/
    ├── Exercicio1.cs            # VerificadorNumero
    ├── Exercicio2.cs            # Media
    ├── Exercicio3.cs            # Tabuada
    ├── Exercicio4.cs            # ContadorNumeros
    ├── Exercicios5.cs           # CalculadoraFatorial
    ├── Exercicio6.cs            # Fibonacci
    ├── Exercicio7.cs            # Login
    ├── Exercicio8.cs            # CalculadoraPotencia
    ├── Exercicio9.cs            # NumerosPrimos
    ├── Exercicio10.cs           # MenuOperacoes
    └── Exercicio11.cs           # ConversorTemperatura
```

Cada classe segue o mesmo padrão:
- Um método público `Executar()`, chamado pelo `Program.cs`.
- Métodos auxiliares privados (`static`) para isolar regras de negócio das operações de entrada/saída no console.

## ▶️ Como Executar

**Pré-requisitos:** [.NET SDK 9.0](https://dotnet.microsoft.com/download) instalado.

```bash
# Restaurar dependências
dotnet restore

# Executar o projeto
dotnet run
```

Ao rodar, o menu principal é exibido no console. Digite o número da opção desejada e pressione Enter. Após a execução de cada exercício, pressione Enter para voltar ao menu, ou digite `0` para sair.

## 🧠 Conceitos praticados

- Estruturas condicionais (`if`, `else if`, `switch`)
- Laços de repetição (`for`, `while`)
- Funções e procedimentos com retorno e parâmetros
- Organização de código em namespaces e classes separadas por responsabilidade
- Boas práticas de Clean Code: nomes descritivos, DRY (evitar repetição), separação de lógica e apresentação
- Tratamento de casos especiais (divisão por zero, expoente/fatorial zero, limites de Kelvin)

## 👤 Autoria

Projeto acadêmico desenvolvido como parte de exercícios de lógica de programação em C#.
