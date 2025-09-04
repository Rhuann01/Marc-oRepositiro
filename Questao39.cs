using System;

namespace CSharpSolutions.Questao39
{
    public class Jogo
    {
        public string Nome { get; set; }

        public Jogo(string nome)
        {
            Nome = nome;
        }
    }

    public class JogoOnline : Jogo
    {
        public string Servidor { get; set; }

        public JogoOnline(string nome, string servidor) : base(nome)
        {
            Servidor = servidor;
        }

        public void Conectar()
        {
            Console.WriteLine($"Conectando ao jogo {Nome} no servidor {Servidor}...");
        }

        public static void Run()
        {
            JogoOnline meuJogoOnline = new JogoOnline("World of Warcraft", "Azralon");
            meuJogoOnline.Conectar();
        }
    }
}

