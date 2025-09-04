using System;

namespace CSharpSolutions.Questao5
{
    public class Quadrado
    {
        public double Lado;

        public Quadrado(double lado)
        {
            Lado = lado;
        }

        public double Area()
        {
            return Lado * Lado;
        }

        public static void Run()
        {
            Quadrado meuQuadrado = new Quadrado(5);
            Console.WriteLine($"A área do quadrado é: {meuQuadrado.Area()}");
        }
    }
}

