using System;

namespace CSharpSolutions.Questao9
{
    public class Produto
    {
        public string Nome;
        public double Preco;

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public void AplicarDesconto()
        {
            Preco *= 0.90;
        }

        public static void Run()
        {
            Produto meuProduto = new Produto("Teclado", 150.00);
            Console.WriteLine($"Preço original: {meuProduto.Preco:F2}");
            meuProduto.AplicarDesconto();
            Console.WriteLine($"Preço com desconto: {meuProduto.Preco:F2}");
        }
    }
}

