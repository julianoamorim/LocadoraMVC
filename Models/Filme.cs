

namespace LocadoraMVC.Models
{
    public class Filme
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public decimal Aluguel { get; set; }
        public List<Locacao> Locacoes { get; set; } = new(); // Navegação inversa

        public Filme(){}
        public Filme(int id, string? nome, decimal aluguel)
        {
            Id = id;
            Nome = nome;
            Aluguel = aluguel;
        }
    }
}