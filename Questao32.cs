using System;

namespace CSharpSolutions.Questao32
{
    public class Veiculo
    {
        public int Velocidade { get; set; }
    }

    public class Carro : Veiculo
    {
        public void Buzinar()
        {
            Console.WriteLine("Buzina: Bi-bi!");
        }

        public static void Run()
        {
            Carro meuCarro = new Carro();
            meuCarro.Velocidade = 60;
            Console.WriteLine($"Velocidade do carro: {meuCarro.Velocidade} km/h");
            meuCarro.Buzinar();
        }
    }
}

