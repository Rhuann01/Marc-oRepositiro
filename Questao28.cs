using System;

namespace CSharpSolutions.Questao28
{
    public class Forma
    {
        private double _area;

        public double Area
        {
            get { return _area; }
        }

        public Forma(double baseVal, double alturaVal)
        {
            _area = baseVal * alturaVal; // Exemplo simples para um retângulo
        }

        public static void Run()
        {
            Forma retangulo = new Forma(10, 5);
            Console.WriteLine($"Área da forma: {retangulo.Area}");
        }
    }
}

