using LocadoraMVC.Models;

namespace LocadoraMVC.Data
{
    public class SeedingService
    {
        private readonly LocadoraDBContext _context;

        public SeedingService(LocadoraDBContext context)
        {
            _context = context;
        }

        //Popular a base dados
        public void Seed()
        {
            if(_context.Filmes.Any() && _context.Clientes.Any())
            {
                return; //DB ja foi populado
            }
            Filme f1 = new Filme(1, "O Retorno", 7.50M);
            Filme f2 = new Filme(2, "Dracula", 6.50M);
            Filme f3 = new Filme(3, "Panico", 5.00M);
            Cliente c1 = new Cliente(1, "Juliano", "99819-3781");
            Cliente c2 = new Cliente(2, "Rosemary", "9999-9999");

            _context.Filmes.AddRange(f1, f2, f3);
            _context.Clientes.AddRange(c1, c2);
            _context.SaveChanges();
            Console.WriteLine("Base de Dados Populada");
        }
    }
}