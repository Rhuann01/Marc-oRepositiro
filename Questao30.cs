using System;
using System.Collections.Generic;

namespace CSharpSolutions.Questao30
{
    public class Configuracao
    {
        private Dictionary<string, string> _configuracoes;

        public Configuracao()
        {
            _configuracoes = new Dictionary<string, string>();
        }

        public void SetConfig(string chave, string valor)
        {
            _configuracoes[chave] = valor;
        }

        public string GetConfig(string chave)
        {
            if (_configuracoes.ContainsKey(chave))
            {
                return _configuracoes[chave];
            }
            return "Chave não encontrada.";
        }

        public static void Run()
        {
            Configuracao config = new Configuracao();
            config.SetConfig("tema", "escuro");
            config.SetConfig("idioma", "portugues");

            Console.WriteLine($"Tema: {config.GetConfig("tema")}");
            Console.WriteLine($"Idioma: {config.GetConfig("idioma")}");
            Console.WriteLine($"Fonte: {config.GetConfig("fonte")}");
        }
    }
}

