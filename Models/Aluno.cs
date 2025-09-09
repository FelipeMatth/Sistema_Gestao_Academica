namespace WebLPBCC.Models
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Matricula  { get; set; }
        public int CursoId { get; set; }
        public Curso Curso { get; set; }
        public List<Matricula> Matriculas { get; set; }
    }
}
