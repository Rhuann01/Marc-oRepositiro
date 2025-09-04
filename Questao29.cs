using System;

namespace CSharpSolutions.Questao29
{
    public class Empregado
    {
        private double _salario;

        public Empregado(double salario)
        {
            _salario = salario;
        }

        public double CalcularBonus()
        {
            return _salario * 0.10;
        }

        public static void Run()
        {
            Empregado emp = new Empregado(3000.00);
            Console.WriteLine($"Bônus do empregado: {emp.CalcularBonus():F2}");
        }
    }
}

