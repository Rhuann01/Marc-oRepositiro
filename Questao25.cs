using System;

namespace CSharpSolutions.Questao25
{
    public class Carro
    {
        private int _velocidade;
        private const int VELOCIDADE_MAXIMA = 200;

        public int Velocidade
        {
            get { return _velocidade; }
            private set { _velocidade = value; }
        }

        public void Acelerar(int incremento)
        {
            if (_velocidade + incremento <= VELOCIDADE_MAXIMA)
            {
                _velocidade += incremento;
                Console.WriteLine($"Acelerando. Velocidade atual: {_velocidade} km/h");
            }
            else
            {
                _velocidade = VELOCIDADE_MAXIMA;
                Console.WriteLine($"Velocidade máxima atingida: {_velocidade} km/h");
            }
        }

        public static void Run()
        {
            Carro meuCarro = new Carro();
            meuCarro.Acelerar(50);
            meuCarro.Acelerar(100);
            meuCarro.Acelerar(80);
            Console.WriteLine($"Velocidade final: {meuCarro.Velocidade} km/h");
        }
    }
}

