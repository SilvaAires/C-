using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_04_Metodos.Models
{
    public class Curso
    {
        private string? _nome;
        private int _cargaHoraria;
        private List<Pessoa> _alunos = new List<Pessoa>();
        private List<Pessoa> alunosRemovidos = new List<Pessoa>();
        public string Nome
        {
            get { return _nome ?? string.Empty; }
            set { _nome = value; }
        }
        public int CargaHoraria
        {
            get { return _cargaHoraria; }
            set { _cargaHoraria = value; }
        }
        public List<Pessoa> Alunos
        {
            get { return _alunos ?? new List<Pessoa>(); }
            set { _alunos = value; }
        }
        public void AdicionarAluno(Pessoa aluno)
        {
            if (_alunos == null)
            {
                _alunos = new List<Pessoa>();
            }
            Alunos.Add(aluno);
        }
        public int ObterTotalAlunos()
        {
            return Alunos.Count;
        }
        public List<Pessoa> ListarAlunos()
        {
            return Alunos;
        }
        public void RemoverAluno(Pessoa aluno)
        {
            Alunos.Remove(aluno);
            alunosRemovidos.Add(aluno);
        }
        public List<Pessoa> AlunosRemovidosHist(Pessoa aluno)
        {
            alunosRemovidos.Add(aluno);
            return alunosRemovidos;
        }
        
    }
}