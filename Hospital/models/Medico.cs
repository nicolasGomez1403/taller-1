// Hospital/Models/Medico.cs
namespace Hospital;

// HERENCIA: Medico hereda de Persona
public class Medico : Persona
{
    public string Especialidad { get; set; }
    public string NumRegistro { get; set; }

    public Medico(long id, string nombre, int edad, string telefono, string especialidad, string numRegistro)
        : base(id, nombre, edad, telefono)
    {
        Especialidad = especialidad;
        NumRegistro = numRegistro;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Esp: {Especialidad} | Reg: {NumRegistro}";
    }
}