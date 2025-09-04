using System;

namespace CSharpSolutions.Questao35
{
    public class Conta
    {
        public double Saldo { get; set; }

        public Conta(double saldoInicial)
        {
            Saldo = saldoInicial;
        }
    }

    public class ContaPoupanca : Conta
    {
        public ContaPoupanca(double saldoInicial) : base(saldoInicial)
        {
        }

        public void RenderJuros()
        {
            Saldo += Saldo * 0.01;
            Console.WriteLine($"Juros aplicados. Novo saldo: {Saldo:F2}");
        }

        public static void Run()
        {
            ContaPoupanca minhaPoupanca = new ContaPoupanca(1000.00);
            Console.WriteLine($"Saldo inicial: {minhaPoupanca.Saldo:F2}");
            minhaPoupanca.RenderJuros();
        }
    }
}

