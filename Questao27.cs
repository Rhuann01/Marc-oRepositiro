using System;
using System.Collections.Generic;

namespace CSharpSolutions.Questao27
{
    public class Banco
    {
        private List<int> _contasIds;

        public Banco()
        {
            _contasIds = new List<int>();
        }

        public void AdicionarConta(int id)
        {
            if (!_contasIds.Contains(id))
            {
                _contasIds.Add(id);
                Console.WriteLine($"Conta {id} adicionada.");
            }
            else
            {
                Console.WriteLine($"Conta {id} já existe.");
            }
        }

        public void RemoverConta(int id)
        {
            if (_contasIds.Remove(id))
            {
                Console.WriteLine($"Conta {id} removida.");
            }
            else
            {
                Console.WriteLine($"Conta {id} não encontrada.");
            }
        }

        public void ListarContas()
        {
            Console.WriteLine("Contas no banco:");
            foreach (int id in _contasIds)
            {
                Console.WriteLine($"- {id}");
            }
        }

        public static void Run()
        {
            Banco meuBanco = new Banco();
            meuBanco.AdicionarConta(101);
            meuBanco.AdicionarConta(102);
            meuBanco.AdicionarConta(101);
            meuBanco.ListarContas();
            meuBanco.RemoverConta(102);
            meuBanco.RemoverConta(103);
            meuBanco.ListarContas();
        }
    }
}

