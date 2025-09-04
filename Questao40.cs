using System;

namespace CSharpSolutions.Questao40
{
    public class BibliotecaItem
    {
        public string Titulo { get; set; }

        public BibliotecaItem(string titulo)
        {
            Titulo = titulo;
        }
    }

    public class Livro : BibliotecaItem
    {
        public string Autor { get; set; }

        public Livro(string titulo, string autor) : base(titulo)
        {
            Autor = autor;
        }

        public static void Run()
        {
            Livro meuLivro = new Livro("1984", "George Orwell");
            Console.WriteLine($"Livro: {meuLivro.Titulo}, Autor: {meuLivro.Autor}");

            Revista minhaRevista = new Revista("National Geographic", 250);
            Console.WriteLine($"Revista: {minhaRevista.Titulo}, Edição: {minhaRevista.Edicao}");
        }
    }

    public class Revista : BibliotecaItem
    {
        public int Edicao { get; set; }

        public Revista(string titulo, int edicao) : base(titulo)
        {
            Edicao = edicao;
        }
    }
}

