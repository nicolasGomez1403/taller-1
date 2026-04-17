// Hospital/Models/Paciente.cs
namespace Hospital;

// HERENCIA: Paciente hereda de Persona
public class Paciente : Persona
{
    public string TipoSangre { get; set; }
    public string Eps { get; set; }

    public Paciente(long id, string nombre, int edad, string telefono, string tipoSangre, string eps)
        : base(id, nombre, edad, telefono)
    {
        TipoSangre = tipoSangre;
        Eps = eps;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Sangre: {TipoSangre} | EPS: {Eps}";
    }
}