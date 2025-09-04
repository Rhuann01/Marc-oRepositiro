using System;

namespace CSharpSolutions.Questao3
{
    public class Animal
    {
        public string Nome;
        public int Idade;

        public Animal(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

        public static void Run()
        {
            Animal meuAnimal = new Animal("Rex", 5);
            Console.WriteLine($"Nome: {meuAnimal.Nome}, Idade: {meuAnimal.Idade}");
        }
    }
}

