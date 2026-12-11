using System;

namespace OrganizadorDeTarefas
{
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

            tarefa2.MarcarComoConcluida();

            Console.WriteLine("\n=== DEPOIS DE CONCLUIR A TAREFA ESCOLAR ===\n");
            tarefa1.ExibirDados();
            Console.WriteLine();
            tarefa2.ExibirDados();
        }
    }
}
