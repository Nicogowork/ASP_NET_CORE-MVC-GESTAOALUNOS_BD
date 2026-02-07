using GestaoAlunosBDMemoria.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoAlunosBDMemoria.Data
{
    public class AlunoDbContext : DbContext
    {
        public AlunoDbContext(DbContextOptions<AlunoDbContext> options) : base(options)
        {
        }
        public DbSet<Aluno> Alunos { get; set; }
    }
}