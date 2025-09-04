using System;

namespace CSharpSolutions.Questao14
{
    public class Veiculo
    {
        public string Marca;
        public string Modelo;

        public Veiculo(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
        }

        public void Acelerar()
        {
            Console.WriteLine("Acelerando!");
        }

        public static void Run()
        {
            Veiculo meuVeiculo = new Veiculo("Ford", "Ka");
            meuVeiculo.Acelerar();
        }
    }
}

