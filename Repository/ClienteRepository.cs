using LocadoraMVC.Data;
using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;

namespace LocadoraMVC.Repository
{
    public class ClienteRepository : IRepository<Cliente>
    {
        private readonly LocadoraDBContext _locadoraContex; // variavel privada
        public ClienteRepository(LocadoraDBContext locadoraContex)
        {
            _locadoraContex = locadoraContex;
        }

        public List<Cliente> BuscarTodos()
        {
            return _locadoraContex.Clientes.ToList();
        }
        public Cliente AddEntidade(Cliente cliente)
        {
            _locadoraContex.Clientes.Add(cliente);
            _locadoraContex.SaveChanges();
            return cliente;
        }

        public Cliente GetById(int id)
        {
            Cliente cliente =_locadoraContex.Clientes.FirstOrDefault(l => l.Id == id) ?? throw new NullReferenceException("Cliente Nao Encontrado");
            return cliente;
        }

        public string Delete(int id)
        {
            if(_locadoraContex.Locacao.Any(c => c.Cliente.Id == id))
            {
                return "Cliente com locacao. Termine a locacao primeiro";
            }
            Cliente cliente = _locadoraContex.Clientes.FirstOrDefault(f => f.Id.Equals(id)) ?? throw new NullReferenceException("Filme Nao Encontrado");
            _locadoraContex.Clientes.Remove(cliente);
            _locadoraContex.SaveChanges();
            return "Cliente Deletado";
        }
    }
}