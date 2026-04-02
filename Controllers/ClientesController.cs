using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraMVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IRepository<Cliente> _clienteRepository;

        public ClientesController(IRepository<Cliente> clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public IActionResult Index()
        {
            List<Cliente> Clientes = _clienteRepository.BuscarTodos();
            return View(Clientes);
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(Cliente cliente)
        {
            Random rnd = new Random();
            cliente.Id = rnd.Next(3,99);
            _clienteRepository.AddEntidade(cliente);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Deletar(int id)
        {
            string resposta = _clienteRepository.Delete(id);
            TempData["Mensagem"] = resposta;
            return RedirectToAction("Index");
        }
    }
}