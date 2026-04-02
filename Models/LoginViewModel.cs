using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LocadoraMVC.Models
{
    public class LoginViewModel
    {
        // Mapeia Cliente.Nome
        [Required(ErrorMessage = "Nome obrigatório")]
        public string? Nome { get; set; }
 
        // Mapeia Cliente.Password
        [Required(ErrorMessage = "Senha obrigatória")]
        public string? Password { get; set; }
 
        // Mensagem de erro exibida na View
        public string? ErrorMessage { get; set; }
    }
}