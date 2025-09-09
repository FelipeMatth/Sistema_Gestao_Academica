using Microsoft.EntityFrameworkCore;
using WebLPBCC.Models;

namespace WebLPBCC.Models
{
    public class Contexto:DbContext
    {
        public Contexto(DbContextOptions<Contexto> options) : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Pofessor> Pofessores { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Aluno)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(m => m.AlunoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Matricula>()
                .HasOne(m => m.Disciplina)
                .WithMany(d => d.Matriculas)
                .HasForeignKey(m => m.DisciplinaId)
                .OnDelete(DeleteBehavior.NoAction);
        }

    }

    
}
