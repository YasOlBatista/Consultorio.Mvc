using Consultorio.Mvc.Models;

namespace Consultorio.MVC.Models
{
    public class MedicoView
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Crm { get; set; }
        public int ConsultorioId { get; set; }
        public ConsultorioView? Consultorio { get; set; }
    }
}