using System.ComponentModel.DataAnnotations;

namespace BookLibrary.UI.Models
{
    public enum Estado
    {
        Disponible,
        Prestado,
        Reservado,

        [Display(Name = "Pendiente de lectura")]
        Pendiente_Lectura,
        Leido,
        [Display(Name = "Quiero leerlo")]
        Quiero
    }
    public class Book
    {
       public required string Codigo { get; set; }
       public required string Titulo { get; set; }
       public required string Autor { get; set; }
       public int Year { get; set; }
       public string Publisher { get; set; } = string.Empty;
       public string ImageUrl { get; set; } = string.Empty;
        public Estado Estado { get; set; }
    }
}
