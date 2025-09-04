using System;

namespace CSharpSolutions.Questao38
{
    public class Transporte
    {
        public virtual void Mover()
        {
            Console.WriteLine("Transporte se movendo.");
        }
    }

    public class Aviao : Transporte
    {
        public double Altitude { get; set; }

        public override void Mover()
        {
            Console.WriteLine("Voar");
        }

        public static void Run()
        {
            Aviao meuAviao = new Aviao();
            meuAviao.Altitude = 10000;
            meuAviao.Mover();
            Console.WriteLine($"Altitude: {meuAviao.Altitude} metros");
        }
    }
}

