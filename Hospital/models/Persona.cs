// Hospital/Models/Persona.cs
namespace Hospital;

// HERENCIA: clase base abstracta
public abstract class Persona
{
    public long Id { get; set; }
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Telefono { get; set; }

    protected Persona(long id, string nombre, int edad, string telefono)
    {
        Id = id;
        Nombre = nombre;
        Edad = edad;
        Telefono = telefono;
    }

    public override string ToString()
    {
        return $"[{Id}] {Nombre} - Edad: {Edad} - Tel: {Telefono}";
    }
}