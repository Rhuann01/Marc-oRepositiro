using System;

namespace CSharpSolutions.Questao2
{
    public class Carro
    {
        public string Cor = "Vermelho";

        public static void Run()
        {
            Carro meuCarro = new Carro();
            Console.WriteLine($"A cor do carro é: {meuCarro.Cor}");
        }
    }
}

