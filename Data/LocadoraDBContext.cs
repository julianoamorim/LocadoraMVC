
using LocadoraMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LocadoraMVC.Data
{
    public class LocadoraDBContext : DbContext
    {
        public LocadoraDBContext(DbContextOptions<LocadoraDBContext> options) : base(options){}
        public DbSet<Filme> Filmes => Set<Filme>();
        public DbSet<Cliente> Clientes => Set<Cliente>(); //impede chamada de nulo
        public DbSet<Locacao> Locacao => Set<Locacao>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data source=locadora.db");
    }
}