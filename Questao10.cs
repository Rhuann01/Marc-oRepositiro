using System;

namespace CSharpSolutions.Questao10
{
    public class Ponto
    {
        public double X;
        public double Y;

        public Ponto(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double DistanciaOrigem()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public static void Run()
        {
            Ponto meuPonto = new Ponto(3, 4);
            Console.WriteLine($"Distância da origem: {meuPonto.DistanciaOrigem():F2}");
        }
    }
}

