using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova_02.Models
{
    public class Pessoa
    {
        private int _id;
        private int _fkSuite;
        private string? _nome;
        private string? _sobrenome;
        public Pessoa() { }
        public Pessoa(int id, string nome, string sobrenome, int fkSuite)
        {
            Id = id;
            Nome = nome;
            Sobrenome = sobrenome;
            _fkSuite = fkSuite;
        }
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Nome
        {
            get { return _nome ?? string.Empty; }
            set { _nome = value; }
        }
        public string Sobrenome
        {
            get { return _sobrenome ?? string.Empty; }
            set { _sobrenome = value; }
        }
        public int FkSuite
        {
            get { return _fkSuite; }
            set { _fkSuite = value; }
        }
        public override string ToString()
        {
            return $"Id: {Id} \nnome: {Nome} {Sobrenome} \nReserva ID: {FkSuite}";
        }        
    }
}