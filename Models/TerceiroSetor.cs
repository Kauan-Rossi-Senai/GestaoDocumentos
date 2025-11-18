using System.ComponentModel.DataAnnotations;

namespace GestaoDocumentos.Models
{
    public class TerceiroSetor
    {
        public int Id { get; set; }

        [Display(Name = "Plano social")]
        public string PlanoSocial { get; set; }
        public string CNPJ { get; set; }
        public string Entidade { get; set; }

    }
}
