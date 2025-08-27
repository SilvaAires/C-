using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova_02.Models
{
    public class Suite
    {
        private int _id;
        private string? _tipoSuite;
        private int _capacidade;
        private decimal _valorDiaria;
        public Suite() { }
        public Suite(int id, string tipoSuite, int capacidade, decimal valorDiaria)
        {
            Id = id;
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            ValorDiaria = valorDiaria;
        }
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string TipoSuite
        {
            get { return _tipoSuite ?? string.Empty; }
            set { _tipoSuite = value; }
        }
        public int Capacidade
        {
            get { return _capacidade; }
            set { _capacidade = value; }
        }
        public decimal ValorDiaria
        {
            get { return _valorDiaria; }
            set { _valorDiaria = value; }
        }
        public override string ToString()
        {
            return $"\nReserva ID: {Id} \nTipo de Suite: {TipoSuite} \nCapacidade: {Capacidade} \nValor Diária: {ValorDiaria:C}";
        }
    }
}