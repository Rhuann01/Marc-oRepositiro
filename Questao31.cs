using System;

namespace CSharpSolutions.Questao31
{
    public class Animal
    {
        public virtual string FazerSom()
        {
            return "Som de animal";
        }

        public static void Run()
        {
            Cachorro meuCachorro = new Cachorro();
            Console.WriteLine(meuCachorro.FazerSom());
        }
    }

    public class Cachorro : Animal
    {
        public override string FazerSom()
        {
            return "Latir";
        }
    }
}

