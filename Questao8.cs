using System;

namespace CSharpSolutions.Questao8
{
    public class ContaBancaria
    {
        public double Saldo = 0;

        public void Depositar(double valor)
        {
            Saldo += valor;
        }

        public static void Run()
        {
            ContaBancaria minhaConta = new ContaBancaria();
            minhaConta.Depositar(100.50);
            Console.WriteLine($"Saldo atual: {minhaConta.Saldo:F2}");
        }
    }
}

