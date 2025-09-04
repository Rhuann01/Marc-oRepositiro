using System;

namespace CSharpSolutions.Questao21
{
    public class Pessoa
    {
        private int _idade;

        public int Idade
        {
            get { return _idade; }
            set { _idade = value; }
        }

        public static void Run()
        {
            Pessoa p = new Pessoa();
            p.Idade = 30;
            Console.WriteLine($"Idade: {p.Idade}");
        }
    }
}

