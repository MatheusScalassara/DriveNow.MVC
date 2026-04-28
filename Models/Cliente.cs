using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DriveNow.MVC.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Required, StringLength(11, MinimumLength = 11, ErrorMessage = "CPF deve conter exatamente 11 dígitos.")]
        public string Cpf { get; set; }
        public IFormFile? FotoUpload { get; set; }
        public string? FotoUrl { get; set; }
    }
}
