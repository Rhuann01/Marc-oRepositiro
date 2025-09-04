using System;
using System.Collections.Generic;

namespace CSharpSolutions.Questao17
{
    public class Biblioteca
    {
        public List<string> Livros;

        public Biblioteca()
        {
            Livros = new List<string>();
        }

        public void AdicionarLivro(string titulo)
        {
            Livros.Add(titulo);
        }

        public static void Run()
        {
            Biblioteca minhaBiblioteca = new Biblioteca();
            minhaBiblioteca.AdicionarLivro("Dom Casmurro");
            minhaBiblioteca.AdicionarLivro("A Metamorfose");
            Console.WriteLine("Livros na biblioteca:");
            foreach (string livro in minhaBiblioteca.Livros)
            {
                Console.WriteLine($"- {livro}");
            }
        }
    }
}

