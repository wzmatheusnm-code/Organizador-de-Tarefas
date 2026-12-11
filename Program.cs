using System;

namespace OrganizadorDeTarefas
{
    // Classe base abstrata
    public abstract class Tarefa
    {
        // Encapsulamento: atributos privados
        private string _descricao;
        private bool _concluida;

        // Propriedades públicas para acesso aos dados
        public string Descricao
        {
            get { return _descricao; }
            protected set { _descricao = value; }
        }

        public bool Concluida
        {
            get { return _concluida; }
            private set { _concluida = value; }
        }

        protected Tarefa(string descricao)
        {
            _descricao = descricao;
            _concluida = false;
        }

        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        // Polimorfismo: método virtual
        public virtual void ExibirDados()
        {
            Console.WriteLine($"Descrição: {Descricao}");
            Console.WriteLine($"Status: {(Concluida ? "Concluída" : "Pendente")}");
        }
    }

    // Herança: TarefaPessoal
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

    // Herança: TarefaEscolar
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

    public class Program
    {
        public static void Main(string[] args)
        {
            // Variáveis do tipo Tarefa (polimorfismo)
            Tarefa tarefa1 = new TarefaPessoal("Fazer compras no mercado", "Casa");
            Tarefa tarefa2 = new TarefaEscolar("Resolver lista de exercícios", "Programação", new DateTime(2026, 12, 20));

            Console.WriteLine("=== ANTES DE CONCLUIR ===\n");
            tarefa1.ExibirDados();
            Console.WriteLine();
            tarefa2.ExibirDados();

            // Marca uma (ou mais) como concluída
            tarefa2.MarcarComoConcluida();

            Console.WriteLine("\n=== DEPOIS DE CONCLUIR A TAREFA ESCOLAR ===\n");
            tarefa1.ExibirDados();
            Console.WriteLine();
            tarefa2.ExibirDados();
        }
    }
}
