namespace WebLPBCC.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<Aluno> Alunos { get; set; }
        public List<Disciplina> Disciplinas { get; set; }
    }
}
