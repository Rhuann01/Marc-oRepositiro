using System;

namespace CSharpSolutions.Questao37
{
    public class Produto
    {
        public double Preco { get; set; }

        public Produto(double preco)
        {
            Preco = preco;
        }
    }

    public class ProdutoDigital : Produto
    {
        public double TamanhoArquivo { get; set; }

        public ProdutoDigital(double preco, double tamanhoArquivo) : base(preco)
        {
            TamanhoArquivo = tamanhoArquivo;
        }

        public void Baixar()
        {
            Console.WriteLine($"Baixando produto digital de {TamanhoArquivo} MB.");
        }

        public static void Run()
        {
            ProdutoDigital meuEbook = new ProdutoDigital(29.90, 10.5);
            Console.WriteLine($"Preço do ebook: {meuEbook.Preco:F2}");
            meuEbook.Baixar();
        }
    }
}

