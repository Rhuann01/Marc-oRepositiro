using System;

namespace CSharpSolutions.Questao23
{
    public class Aluno
    {
        private double _nota;

        public double Nota
        {
            get { return _nota; }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    _nota = value;
                }
                else
                {
                    Console.WriteLine("Nota deve ser entre 0 e 10.");
                }
            }
        }

        public static void Run()
        {
            Aluno aluno = new Aluno();
            aluno.Nota = 8.5;
            Console.WriteLine($"Nota do aluno: {aluno.Nota}");
            aluno.Nota = 11;
            Console.WriteLine($"Nota do aluno: {aluno.Nota}");
        }
    }
}

