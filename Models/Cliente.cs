
using System.ComponentModel.DataAnnotations;

namespace GestaoDocumentos.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public DateOnly Nascimento { get; set; }

        [Display(Name = "Plano de Pagamento")]
        public string PlanoPagamento { get; set; }

    }
}
