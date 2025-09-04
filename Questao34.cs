using System;

namespace CSharpSolutions.Questao34
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }

        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }
    }

    public class Aluno : Pessoa
    {
        public double Nota { get; set; }

        public Aluno(string nome, int idade, double nota) : base(nome, idade)
        {
            Nota = nota;
        }

        public void Estudar()
        {
            Console.WriteLine($"{Nome} está estudando.");
        }

        public static void Run()
        {
            Aluno meuAluno = new Aluno("Fernanda", 20, 9.5);
            Console.WriteLine($"Nome: {meuAluno.Nome}, Idade: {meuAluno.Idade}, Nota: {meuAluno.Nota}");
            meuAluno.Estudar();
        }
    }
}

