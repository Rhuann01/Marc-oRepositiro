using System;

namespace CSharpSolutions.Questao24
{
    public class Produto
    {
        private double _preco;

        public Produto(string nome, double preco)
        {
            Nome = nome;
            _preco = preco;
        }

        public string Nome { get; set; }

        public double GetPreco()
        {
            return _preco;
        }

        public void AplicarDesconto(double percentual)
        {
            if (percentual > 0 && _preco * (1 - percentual / 100) >= 0)
            {
                _preco *= (1 - percentual / 100);
                Console.WriteLine($"Desconto de {percentual}% aplicado. Novo preço: {_preco:F2}");
            }
            else
            {
                Console.WriteLine("Não foi possível aplicar o desconto ou resultaria em preço negativo.");
            }
        }

        public static void Run()
        {
            Produto p = new Produto("Mouse", 50.00);
            Console.WriteLine($"Preço inicial: {p.GetPreco():F2}");
            p.AplicarDesconto(10);
            p.AplicarDesconto(100);
            p.AplicarDesconto(50);
        }
    }
}

