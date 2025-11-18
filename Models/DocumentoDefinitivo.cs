using System.ComponentModel.DataAnnotations;

namespace GestaoDocumentos.Models
{
    public class DocumentoDefinitivo
    {
        public int Id { get; set; }
        [Display(Name = "Data de Criação")]
        public DateOnly DataCriacao { get; set; }
        [Display(Name = "Data de Upload")]
        public DateOnly DataUpload { get; set; }
        public string Nome { get; set; }
        public string Caminho { get; set; }
        public string Tipo { get; set; }
        public string Responsavel { get; set; }

        [Display(Name = "Tempo Armazenado")]
        public TimeOnly TempoArmazenado { get; set; }
    }
}
