using System;

namespace CSharpSolutions.Questao11
{
    public class Retangulo
    {
        public double Largura;
        public double Altura;

        public Retangulo(double largura, double altura)
        {
            Largura = largura;
            Altura = altura;
        }

        public double Area()
        {
            return Largura * Altura;
        }

        public static void Run()
        {
            Retangulo meuRetangulo = new Retangulo(10, 5);
            Console.WriteLine($"Área do retângulo: {meuRetangulo.Area()}");
        }
    }
}

