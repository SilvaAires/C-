using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_04_Metodos.Models
{
    public class Venda
    {
        private int _id;
        private string? _produto;
        private decimal _valor;
        public Venda() { }
        public Venda(int id, string produto, decimal valor)
        {
            Id = id;
            Produto = produto;
            Valor = valor;
        }
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Produto
        {
            get { return _produto ?? string.Empty; }
            set { _produto = value; }
        }
        public decimal Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }
        public override string ToString()
        {
            return $"ID: {Id}, Produto: {Produto}, Valor: {Valor:C}";
        }
    }
}