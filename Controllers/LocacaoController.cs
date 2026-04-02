using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using LocadoraMVC.Data;
using LocadoraMVC.Models;
using LocadoraMVC.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraMVC.Controllers
{
    public class LocacaoController : Controller
    {
        private readonly IRepository<Filme> _filmeRepository;
        private readonly IRepository<Cliente> _clienteRepository;
        private readonly IRepository<Locacao> _locacaoRepository;
        private readonly LocadoraDBContext _locadoraContex;

        public LocacaoController(IRepository<Filme> filmeRepository, IRepository<Cliente> clienteRepository, IRepository<Locacao> locacaoRepository, LocadoraDBContext locadoraContex)
        {
            _filmeRepository = filmeRepository;
            _clienteRepository = clienteRepository;
            _locacaoRepository = locacaoRepository;
            _locadoraContex = locadoraContex;
        }

        public IActionResult Index()
        {
            List<Locacao> locacao = _locacaoRepository.BuscarTodos();
            return View(locacao);
        }

        public IActionResult Cadastrar()
        {
            ViewBag.Cliente = _clienteRepository.BuscarTodos();
            ViewBag.Filmes = _filmeRepository.BuscarTodos();
            return View(new Locacao());
        }

        [HttpPost]
        public IActionResult Cadastrar(
            int clienteId,
            List<int> filmesIds,
            string dataLocacao,
            string dataDevolucao)
        {
            // Parse dates from string to DateTime
            if (!DateTime.TryParseExact(dataLocacao, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDataLocacao))
            {
                ModelState.AddModelError("DataLocacao", "Data de Locação inválida.");
            }

            if (!DateTime.TryParseExact(dataDevolucao, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDataDevolucao))
            {
                ModelState.AddModelError("DataDevolucao", "Data de Devolução inválida.");
            }

            Cliente cliente = _clienteRepository.GetById(clienteId);

            List<Filme> filmes = _locadoraContex.Filmes.Where(f => filmesIds.Contains(f.Id)).ToList();

            var novaLocacao = new Locacao(
                cliente: cliente,
                filmes: filmes,
                dataLocacao: parsedDataLocacao,
                dataDevolucao: parsedDataDevolucao
            );
            Console.WriteLine(novaLocacao);
            _locacaoRepository.AddEntidade(novaLocacao);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Deletar(int id)
        {
            string resposta = _locacaoRepository.Delete(id);
            TempData["Mensagem"] = resposta;
            return RedirectToAction("Index");
        }
    }
}