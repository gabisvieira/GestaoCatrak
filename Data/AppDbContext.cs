using GestaoCatrak.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoCatrak.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<AcessoLog> AcessoLog { get; set; }

    }
}
