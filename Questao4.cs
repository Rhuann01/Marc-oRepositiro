using System;

namespace CSharpSolutions.Questao4
{
    public class Livro
    {
        public string Titulo;
        public string Autor;

        public Livro(string titulo, string autor)
        {
            Titulo = titulo;
            Autor = autor;
        }

        public void ExibirInfo()
        {
            Console.WriteLine($"Título: {Titulo}, Autor: {Autor}");
        }

        public static void Run()
        {
            Livro meuLivro = new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry");
            meuLivro.ExibirInfo();
        }
    }
}

