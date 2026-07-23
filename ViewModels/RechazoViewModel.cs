using System.ComponentModel.DataAnnotations;

namespace YuraExtra.ViewModels
{
    public class RechazoViewModel
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Debe capturar un motivo.")]
        [Display(Name = "Motivo de rechazo")]
        public string Motivo { get; set; } = string.Empty;
    }
}
