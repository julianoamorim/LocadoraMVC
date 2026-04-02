using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LocadoraMVC.Models
{
    public class Locacao
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public int ClienteId { get; set; } // Chave estrangeira
        public List<Filme> Filmes { get; set; } = new(); // Navegação para Filmes (tabela de junção automática)
        public DateTime DataLocacao { get; private set; }
        public DateTime DataDevolucao { get; private set; }
        //public decimal ValorTotalLoc { get; set; }
        public Locacao(){}
        public Locacao(Cliente cliente, List<Filme> filmes, DateTime dataLocacao, DateTime dataDevolucao)
        {
            Cliente = cliente;
            ClienteId = cliente.Id;
            Filmes = filmes;
            DataLocacao = dataLocacao;
            DataDevolucao = dataDevolucao;
            //ValorTotalLoc = ValorLocacao();
        }

        public decimal ValorLocacao()
        {
            decimal valor_total = 0.0M;
            TimeSpan duracao = DataDevolucao.Subtract(DataLocacao);
            int dur = duracao.Days;
            foreach(Filme filme in Filmes)
            {
                decimal preco_filme = filme.Aluguel;
                decimal preco_filme_tot = preco_filme*dur;
                valor_total = valor_total + preco_filme_tot;
            }
            return valor_total;
        }
    }
}