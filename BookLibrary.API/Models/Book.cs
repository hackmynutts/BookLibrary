namespace BookLibrary.API.Models
{
    public enum Estado
    {
        Disponible,
        Prestado,
        Reservado
    }
    public class Book
    {
       public required int codigo { get; set; }
       public required string titulo { get; set; }
       public required string autor { get; set; }
       public int year { get; set; }
       public string producer { get; set; } = string.Empty;
       public Estado Estado { get; set; }
    }
}
