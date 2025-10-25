namespace ConsoleComp1.Controller
{
    public class Tarefa
    {
        public int Id { get; set; }
        public object Descricao { get; set; }
        public bool Concluida { get; set; }

        public override string ToString()
        {
            string status = Concluida ? "Concluída" : "Pendete";
            return $"{Id}.{Descricao} - {status}";
        }
    }
}