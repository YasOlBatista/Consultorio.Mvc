using System.ComponentModel.DataAnnotations;

namespace Consultorio.Mvc.Models
{
    public class PacienteView
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "O CPF é obrigatório.")]
        public string Cpf { get; set; }
    }
}
