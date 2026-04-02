using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LocadoraMVC.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string? Nome { get; set; }
        public string? Password { get; set; }
        public string Role { get; set; }
        public string? Telefone { get; set; }
        public Cliente(){}
        public Cliente(int id, string? nome, string? telefone)
        {
            Id = id;
            Nome = nome;
            Telefone = telefone;
        }

    }
}