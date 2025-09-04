using System;

namespace CSharpSolutions.Questao7
{
    public class Circulo
    {
        public double Raio;

        public Circulo(double raio)
        {
            Raio = raio;
        }

        public double Area()
        {
            return Math.PI * Raio * Raio;
        }

        public double Perimetro()
        {
            return 2 * Math.PI * Raio;
        }

        public static void Run()
        {
            Circulo meuCirculo = new Circulo(5);
            Console.WriteLine($"Área do círculo: {meuCirculo.Area():F2}");
            Console.WriteLine($"Perímetro do círculo: {meuCirculo.Perimetro():F2}");
        }
    }
}

