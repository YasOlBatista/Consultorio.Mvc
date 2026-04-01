using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Consultorio.Mvc.Models
{
    public class ConsultorioView
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O Cep é obrigatório.")]
        public string Cep { get; set; }

        [BindNever]
        public string Logradouro { get; set; }

        [BindNever]
        public string Bairro { get; set; }

        [BindNever]
        public string Localidade { get; set; }

        [BindNever]
        public string Uf { get; set; }

        [Required(ErrorMessage = "O Numero é obrigatório.")]
        public string Numero { get; set; }
    }
}
