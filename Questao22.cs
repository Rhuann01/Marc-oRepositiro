using System;

namespace CSharpSolutions.Questao22
{
    public class Conta
    {
        private double _saldo;

        public Conta(double saldoInicial)
        {
            _saldo = saldoInicial;
        }

        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                _saldo += valor;
                Console.WriteLine($"Depósito de {valor:F2} realizado. Novo saldo: {_saldo:F2}");
            }
            else
            {
                Console.WriteLine("Valor de depósito inválido.");
            }
        }

        public void Sacar(double valor)
        {
            if (valor > 0 && _saldo >= valor)
            {
                _saldo -= valor;
                Console.WriteLine($"Saque de {valor:F2} realizado. Novo saldo: {_saldo:F2}");
            }
            else if (valor <= 0)
            {
                Console.WriteLine("Valor de saque inválido.");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente.");
            }
        }

        public double GetSaldo()
        {
            return _saldo;
        }

        public static void Run()
        {
            Conta minhaConta = new Conta(500.00);
            minhaConta.Depositar(150.00);
            minhaConta.Sacar(200.00);
            minhaConta.Sacar(500.00);
            Console.WriteLine($"Saldo final: {minhaConta.GetSaldo():F2}");
        }
    }
}

