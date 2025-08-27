using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova_02.Models
{
    public class Reserva
    {
        private int _id;
        private List<Pessoa>? _hospedes = new List<Pessoa>();
        private List<Pessoa>? _hospedesRemovidos = new List<Pessoa>();
        private List<Suite>? _suitesOcupadas = new List<Suite>();
        private int _diasReservados;
        public Reserva() { }
        public Reserva(int id, int diasReservados)
        {
            Id = id;
            DiasReservados = diasReservados;
        }
        public Reserva(int id, List<Pessoa> hospedes, List<Suite> suitesOcupadas, int diasReservados)
        {
            Id = id;
            Hospedes = hospedes;
            SuitesOcupadas = suitesOcupadas;
            DiasReservados = diasReservados;
        }
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public List<Pessoa> Hospedes
        {
            get { return _hospedes ?? new List<Pessoa>(); }
            set { _hospedes = value; }
        }
        public List<Pessoa> HospedesRemovidos
        {
            get { return _hospedesRemovidos ?? new List<Pessoa>(); }
            set { _hospedesRemovidos = value; }
        }
        public List<Suite> SuitesOcupadas
        {
            get { return _suitesOcupadas ?? new List<Suite>(); }
            set { _suitesOcupadas = value; }
        }
        public int DiasReservados
        {
            get { return _diasReservados; }
            set { _diasReservados = value; }
        }
        public override string ToString()
        {
            return $"\nReserva ID: {Id} \nDias Reservados: {DiasReservados} \nNúmero de Hóspedes: {Hospedes.Count} \nNúmero de Suítes Ocupadas: {SuitesOcupadas.Count}";
        }
        public Boolean CadastrarHopede(Pessoa pessoa)
        {
            try
            {
                Hospedes.Add(pessoa);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível cadastrar o hóspede.", ex);
            }
        }
        public Boolean CadastrarSuite(Suite suite)
        {
            try
            {
                SuitesOcupadas.Add(suite);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possível cadastrar a suíte.", ex);
            }
        }
        
    }
}