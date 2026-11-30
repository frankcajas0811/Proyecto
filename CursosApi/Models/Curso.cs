namespace CursosApi.Models;

public class Curso
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Instructor { get; set; } = string.Empty;
    public int Creditos { get; set; }

    
}

