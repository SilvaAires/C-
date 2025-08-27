using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_04_Metodos.Models
{
    public class Pessoa
    {
        private int _idade;
        private string? _nome;
        public Pessoa() { }
        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }
        public string Nome
        {
            get { return _nome ?? string.Empty; }
            set { _nome = value; }
        }
        public int Idade
        {
            get { return _idade; }
            set { _idade = value; }
        }
        public override string ToString()
        {
            return $"Nome: {Nome}, Idade: {Idade}";
        }
    }
}