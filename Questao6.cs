using System;

namespace CSharpSolutions.Questao6
{
    public class Aluno
    {
        public string Nome;
        public double Nota;

        public Aluno(string nome, double nota)
        {
            Nome = nome;
            Nota = nota;
        }

        public static void Run()
        {
            Aluno aluno1 = new Aluno("Maria", 8.5);
            Aluno aluno2 = new Aluno("João", 7.0);

            if (aluno1.Nota > aluno2.Nota)
            {
                Console.WriteLine($"{aluno1.Nome} tem a nota maior: {aluno1.Nota}");
            }
            else if (aluno2.Nota > aluno1.Nota)
            {
                Console.WriteLine($"{aluno2.Nome} tem a nota maior: {aluno2.Nota}");
            }
            else
            {
                Console.WriteLine("Ambos os alunos têm a mesma nota.");
            }
        }
    }
}

