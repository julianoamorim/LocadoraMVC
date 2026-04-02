using System.Threading.Tasks;
using LocadoraMVC.Data;
using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocadoraMVC.Repository
{
    //Terminar de mudar chamadas para Async
    public class FilmeRepository : IRepository<Filme>
    {
        private readonly LocadoraDBContext _locadoraContex; // variavel privada
        public FilmeRepository(LocadoraDBContext locadoraContex)
        {
            _locadoraContex = locadoraContex;
        }

        public async Task<List<Filme>> BuscarTodosAsync()
        {
            return await _locadoraContex.Filmes.ToListAsync();
        }
        public async Task AddEntidadeAsync(Filme filme)
        {
            _locadoraContex.Filmes.Add(filme);
            await _locadoraContex.SaveChangesAsync();
        }

        public async Task<Filme> GetByIdAsync(int id)
        {
            var filme = await _locadoraContex.Filmes.FirstOrDefaultAsync(l => l.Id == id) ?? throw new NullReferenceException("Filme Nao Encontrado");
            return filme;
        }

        public async Task<string> DeleteAsync(int id)
        {
            if(_locadoraContex.Locacao.Any(c => c.Filmes.Any(f => f.Id == id)))
            {
                return "Filme com locacao. Termine a locacao primeiro";
            }
            Filme filme = await _locadoraContex.Filmes.FirstOrDefaultAsync(f => f.Id.Equals(id)) ?? throw new NullReferenceException("Filme Nao Encontrado");
            _locadoraContex.Filmes.Remove(filme);
            await _locadoraContex.SaveChangesAsync();
            return "Filme Deletado";
        }
    }
}