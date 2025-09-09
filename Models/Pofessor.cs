namespace WebLPBCC.Models
{
    public class Pofessor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Especialidade { get; set; }
        public List<Disciplina> Disciplinas { get; set; }
    }
}
