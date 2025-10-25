using System;
using ConsoleComp1.Controller;

namespace ConsoleComp1.View
{
    public class Olhar
    {
        Funcoes funcoes = new Funcoes();
        string opcao;

        public void ExibirMenu()
        {
            do
            {
                Console.Clear();
                Console.WriteLine("=== GERENCIADOR DE TAREFAS ===");
                Console.WriteLine("1 - Adicionar tarefa");
                Console.WriteLine("2 - Editar tarefa");
                Console.WriteLine("3 - Concluir tarefa");
                Console.WriteLine("4 - Excluir tarefa");
                Console.WriteLine("5 - Listar tarefas");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");
                opcao = Console.ReadLine();

                Console.Clear();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Descrição da tarefa: ");
                        string desc = Console.ReadLine();
                        Console.WriteLine(funcoes.AdicionarTarefa(desc));
                        break;

                    case "2":
                        Console.Write("ID da tarefa: ");
                        int idEdit = int.Parse(Console.ReadLine());
                        Console.Write("Nova descrição: ");
                        string nova = Console.ReadLine();
                        Console.WriteLine(funcoes.EditarTarefa(idEdit, nova));
                        break;

                    case "3":
                        Console.Write("ID da tarefa: ");
                        int idConc = int.Parse(Console.ReadLine());
                        Console.WriteLine(funcoes.ConcluirTarefa(idConc));
                        break;

                    case "4":
                        Console.Write("ID da tarefa: ");
                        int idExc = int.Parse(Console.ReadLine());
                        Console.WriteLine(funcoes.ExcluirTarefa(idExc));
                        break;

                    case "5":
                        var lista = funcoes.ListarTarefas();
                        if (lista.Count == 0)
                            Console.WriteLine("Nenhuma tarefa cadastrada.");
                        else
                            foreach (var t in lista)
                                Console.WriteLine(t);
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();

            } while (opcao != "0");
        }
    }
}
