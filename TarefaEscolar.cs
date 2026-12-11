using System;

namespace OrganizadorDeTarefas
{
    public class TarefaEscolar : Tarefa
    {
        private string _materia;
        private DateTime _dataEntrega;

        public string Materia
        {
            get { return _materia; }
            set { _materia = value; }
        }

        public DateTime DataEntrega
        {
            get { return _dataEntrega; }
            set { _dataEntrega = value; }
        }

        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega) : base(descricao)
        {
            _materia = materia;
            _dataEntrega = dataEntrega;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("[Tarefa Escolar]");
            base.ExibirDados();
            Console.WriteLine($"Matéria: {Materia}");
            Console.WriteLine($"Data de entrega: {DataEntrega:dd/MM/yyyy}");
        }
    }
}
