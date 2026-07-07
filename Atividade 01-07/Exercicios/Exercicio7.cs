using System;

namespace MeuProjeto.Exercicios
{
    public static class Login
    {
        const string usuario_correto = "admin";
        const string senha_correta = "4321";
        const int max_tentativas = 3;

        public static void Executar()
        {
            bool acessoLiberado = false;

            for (int tentativa = 1; tentativa <= max_tentativas; tentativa++)
            {
                Console.Write("Usuário: ");
                string usuario = Console.ReadLine();

                Console.Write("Senha: ");
                string senha = Console.ReadLine();

                if (LoginValido(usuario, senha))
                {
                    acessoLiberado = true;
                    break;
                }

                int tentativasRestantes = max_tentativas - tentativa;

                if (tentativasRestantes > 0)
                    Console.WriteLine($"Senha incorreta. Tentativas restantes: {tentativasRestantes}");
            }

            if (acessoLiberado)
                Console.WriteLine("Acesso liberado! Bem-vindo(a)!");
            else
                Console.WriteLine("Acesso bloqueado! Entre em contato com o suporte.");
        }

        static bool LoginValido(string usuario, string senha)
        {
            return usuario == usuario_correto && senha == senha_correta;
        }
    }
}        