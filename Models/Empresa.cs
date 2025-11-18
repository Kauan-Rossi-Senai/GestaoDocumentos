using System.ComponentModel.DataAnnotations;

namespace GestaoDocumentos.Models
{
    public class Empresa
    {
        public int Id { get; set; }

        [Display(Name = "Plano Social")]
        public string PlanoSocial { get; set; }
        public string CNPJ { get; set; }
        public string ISS { get; set; }
        public string Ramo { get; set; }
    }

}
