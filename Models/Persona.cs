namespace ColaAtencion.Models;

public class Persona{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public Persona(int id, string nombre){
        Id = id;
        Nombre = nombre;
    }
}