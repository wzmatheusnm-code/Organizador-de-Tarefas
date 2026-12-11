using System;

namespace OrganizadorDeTarefas
{
    // Classe base abstrata
    public abstract class Tarefa
    {
        // Encapsulamento: atributos privados
        private string _descricao;
        private bool _concluida;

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
}
