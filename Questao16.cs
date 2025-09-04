using System;

namespace CSharpSolutions.Questao16
{
    public class Usuario
    {
        public string Nome;
        public string Email;

        public Usuario(string nome, string email)
        {
            Nome = nome;
            Email = email;
        }

        public void AlterarEmail(string novoEmail)
        {
            Email = novoEmail;
        }

        public static void Run()
        {
            Usuario meuUsuario = new Usuario("Ana", "ana@example.com");
            Console.WriteLine($"Email original: {meuUsuario.Email}");
            meuUsuario.AlterarEmail("ana.nova@example.com");
            Console.WriteLine($"Email alterado: {meuUsuario.Email}");
        }
    }
}

