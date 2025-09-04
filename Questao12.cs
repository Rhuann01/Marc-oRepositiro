using System;

namespace CSharpSolutions.Questao12
{
    public class Funcionario
    {
        public string Nome;
        public double Salario;

        public Funcionario(string nome, double salario)
        {
            Nome = nome;
            Salario = salario;
        }

        public void AumentarSalario(double percentual)
        {
            Salario += Salario * (percentual / 100);
        }

        public static void Run()
        {
            Funcionario meuFuncionario = new Funcionario("Carlos", 2000.00);
            Console.WriteLine($"Salário inicial: {meuFuncionario.Salario:F2}");
            meuFuncionario.AumentarSalario(10);
            Console.WriteLine($"Salário com aumento: {meuFuncionario.Salario:F2}");
        }
    }
}

