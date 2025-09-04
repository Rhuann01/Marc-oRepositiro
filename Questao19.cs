using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpSolutions.Questao19
{
    public class Agenda
    {
        public List<string> Contatos;

        public Agenda(List<string> contatos)
        {
            Contatos = contatos;
        }

        public string BuscarContato(string nome)
        {
            return Contatos.FirstOrDefault(c => c.Contains(nome, StringComparison.OrdinalIgnoreCase));
        }

        public static void Run()
        {
            List<string> meusContatos = new List<string> { "Alice", "Bob", "Charlie" };
            Agenda minhaAgenda = new Agenda(meusContatos);

            Console.WriteLine($"Buscando 'Bob': {minhaAgenda.BuscarContato("Bob")}");
            Console.WriteLine($"Buscando 'David': {minhaAgenda.BuscarContato("David")}");
        }
    }
}

