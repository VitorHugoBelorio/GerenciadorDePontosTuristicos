using GerenciadorDePontosTuristicos.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDePontosTuristicos.Data
{
    // O ApplicationDbContext representa a conexao da aplicacao com o banco via Entity Framework.
    // Nele eu exponho as entidades que serao persistidas e aplico os mapeamentos de banco.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Esse DbSet representa a tabela de pontos turisticos no contexto do EF.
        public DbSet<PontoTuristico> PontosTuristicos => Set<PontoTuristico>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aqui eu mando o EF carregar automaticamente as configuracoes mapeadas na pasta Data/Configurations.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
