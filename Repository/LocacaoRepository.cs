using LocadoraMVC.Data;
using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LocadoraMVC.Repository
{
    public class LocacaoRepository : IRepository<Locacao>
    {
        private readonly LocadoraDBContext _locadoraContex; // variavel privada
        public LocacaoRepository(LocadoraDBContext locadoraContex)
        {
            _locadoraContex = locadoraContex;
        }

        public List<Locacao> BuscarTodos()
        {
            return _locadoraContex.Locacao
                .Include(c => c.Cliente)
                .Include(f => f.Filmes)
                .ToList();
        }
        public Locacao AddEntidade(Locacao locacao)
        {
            foreach(var filme in locacao.Filmes)
            {
                _locadoraContex.Filmes.Attach(filme); // Anexa os filmes já existentes ao contexto para evitar duplicatas
            }
            _locadoraContex.Locacao.Add(locacao);
            _locadoraContex.SaveChanges();
            return locacao;
        }

        public Locacao GetById(int id)
        {
            Locacao locacao =_locadoraContex.Locacao.FirstOrDefault(l => l.Id == id) ?? throw new NullReferenceException("Locação Nao Encontrada");
            return locacao;
        }

        public string Delete(int id)
        {
            Locacao locacao = _locadoraContex.Locacao.FirstOrDefault(f => f.Id.Equals(id)) ?? throw new NullReferenceException("Filme Nao Encontrado");
            _locadoraContex.Locacao.Remove(locacao);
            _locadoraContex.SaveChanges();
            return "Locação Excluida";
        }

    }
}