using System;

namespace CSharpSolutions.Questao26
{
    public class Usuario
    {
        private string _senha;

        public Usuario(string senha)
        {
            _senha = senha;
        }

        public bool Autenticar(string senhaInformada)
        {
            return _senha == senhaInformada;
        }

        public static void Run()
        {
            Usuario user = new Usuario("minhasenha123");
            Console.WriteLine($"Autenticação com 'minhasenha123': {user.Autenticar("minhasenha123")}");
            Console.WriteLine($"Autenticação com 'senhaerrada': {user.Autenticar("senhaerrada")}");
        }
    }
}

