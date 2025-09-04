using System;

namespace CSharpSolutions.Questao36
{
    public class Funcionario
    {
        public double Salario { get; set; }

        public Funcionario(double salario)
        {
            Salario = salario;
        }
    }

    public class Gerente : Funcionario
    {
        public double Bonus { get; set; }

        public Gerente(double salario, double bonus) : base(salario)
        {
            Bonus = bonus;
        }

        public double CalcularSalarioTotal()
        {
            return Salario + Bonus;
        }

        public static void Run()
        {
            Gerente meuGerente = new Gerente(5000.00, 1000.00);
            Console.WriteLine($"Salário total do gerente: {meuGerente.CalcularSalarioTotal():F2}");
        }
    }
}

