using System;

namespace CSharpSolutions.Questao18
{
    public class Calculadora
    {
        public double Somar(double a, double b)
        {
            return a + b;
        }

        public double Subtrair(double a, double b)
        {
            return a - b;
        }

        public double Multiplicar(double a, double b)
        {
            return a * b;
        }

        public double Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Erro: Divisão por zero!");
                return 0;
            }
            return a / b;
        }

        public static void Run()
        {
            Calculadora calc = new Calculadora();
            Console.WriteLine($"Soma: {calc.Somar(10, 5)}");
            Console.WriteLine($"Subtração: {calc.Subtrair(10, 5)}");
            Console.WriteLine($"Multiplicação: {calc.Multiplicar(10, 5)}");
            Console.WriteLine($"Divisão: {calc.Dividir(10, 5)}");
            Console.WriteLine($"Divisão por zero: {calc.Dividir(10, 0)}");
        }
    }
}

