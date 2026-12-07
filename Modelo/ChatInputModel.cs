using System.ComponentModel.DataAnnotations;

namespace BlazorIA.Modelo
{
    public class ChatInputModel
    {
        [Required(ErrorMessage = "Escribe un mensaje.")]
        public string Texto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debes seleccionar un modelo de IA.")]
        public string ModeloIA { get; set; } = "gpt-5-nano";
    }
}
