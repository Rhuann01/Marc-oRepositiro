using System;

namespace CSharpSolutions.Questao33
{
    public class Forma
    {
        public double Lado { get; set; }

        public virtual double Area()
        {
            return 0;
        }
    }

    public class Quadrado : Forma
    {
        public Quadrado(double lado)
        {
            Lado = lado;
        }

        public override double Area()
        {
            return Lado * Lado;
        }

        public static void Run()
        {
            Quadrado meuQuadrado = new Quadrado(7);
            Console.WriteLine($"Área do quadrado: {meuQuadrado.Area()}");
        }
    }
}

