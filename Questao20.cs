using System;

namespace CSharpSolutions.Questao20
{
    public class Jogo
    {
        public string Nome;
        public string Plataforma;

        public Jogo(string nome, string plataforma)
        {
            Nome = nome;
            Plataforma = plataforma;
        }

        public void Jogar()
        {
            Console.WriteLine($"Iniciando {Nome} na plataforma {Plataforma}...");
        }

        public static void Run()
        {
            Jogo meuJogo = new Jogo("The Witcher 3", "PC");
            meuJogo.Jogar();
        }
    }
}

