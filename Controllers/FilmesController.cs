using System.Security.Cryptography;
using System.Threading.Tasks;
using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace LocadoraMVC.Controllers
{
    public class FilmesController : Controller
    {
        private readonly IRepository<Filme> _filmeRepository;

        public FilmesController(IRepository<Filme> filmeRepository)
        {
            _filmeRepository = filmeRepository;
        }

        public async Task<IActionResult> Index()
        {
            List<Filme> filmes = await _filmeRepository.BuscarTodosAsync();
            return View(filmes);
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(Filme filme)
        {
            await _filmeRepository.AddEntidadeAsync(filme);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            string resposta = await _filmeRepository.DeleteAsync(id);
            TempData["Mensagem"] = resposta;
            return RedirectToAction("Index");
        }
    }
}