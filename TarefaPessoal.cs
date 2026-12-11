using System;

namespace OrganizadorDeTarefas
{
    public class TarefaPessoal : Tarefa
    {
        private string _categoria;

        public string Categoria
        {
            get { return _categoria; }
            set { _categoria = value; }
        }

        public TarefaPessoal(string descricao, string categoria) : base(descricao)
        {
            _categoria = categoria;
        }

        public override void ExibirDados()
        {
            Console.WriteLine("[Tarefa Pessoal]");
            base.ExibirDados();
            Console.WriteLine($"Categoria: {Categoria}");
        }
    }
}
