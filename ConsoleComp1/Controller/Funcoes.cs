using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleComp1.Controller
{
    public class Funcoes
    {
        private List<Tarefa> _tarefas = new List<Tarefa>();
        private int _contadorId = 1;

        public string AdicionarTarefa(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                return "Descrição Inválida!";

            else if (descricao.All(char.IsDigit))
            {
                return "A descrição não pode ter apenas números!";
            }

            else if (descricao.Length < 3)
            {
                return "A descrição tem que ter mais de 3 caracteres!";
            }

                _tarefas.Add(new Tarefa
                {

                    Id = _contadorId++,
                    Descricao = descricao.Trim(),
                    Concluida = false
                });
            
            return "Tarefa Adicionada!";
        }
        public string EditarTarefa(int id, string novaDescricao)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null) return "Tarefa Inválida!";
            tarefa.Descricao = novaDescricao;
            return "Tarefa editada com sucesso";

        }
        public string ConcluirTarefa(int id)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null) return "Tarefa não encontrada";
            tarefa.Concluida = true;
            return "Tarefa Concluida com Sucesso!";
        }

        public string ExcluirTarefa(int id)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);
            if (tarefa == null) return null;
            _tarefas.Remove(tarefa);
            return "Tarefa excluída com Sucesso!";
        }

        public List<Tarefa> ListarTarefas()
        {
            return _tarefas;
        }
    }
}
