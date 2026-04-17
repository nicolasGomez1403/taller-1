// Hospital/Models/Sala.cs
namespace Hospital;

// AGREGACIÓN: Sala contiene una lista de Pacientes, pero los pacientes pueden existir sin la sala
public class Sala
{
    public int Numero { get; set; }
    public string Tipo { get; set; }
    public int Capacidad { get; set; }

    // AGREGACIÓN: los Pacientes existen independientemente de la Sala
    public List<Paciente> Pacientes { get; set; }

    public Sala(int numero, string tipo, int capacidad)
    {
        Numero = numero;
        Tipo = tipo;
        Capacidad = capacidad;
        Pacientes = new List<Paciente>();
    }

    public bool AgregarPaciente(Paciente p)
    {
        if (Pacientes.Count >= Capacidad) return false;
        Pacientes.Add(p);
        return true;
    }

    public bool RemoverPaciente(long idPaciente)
    {
        var p = Pacientes.Find(x => x.Id == idPaciente);
        if (p == null) return false;
        Pacientes.Remove(p);
        return true;
    }

    public override string ToString()
    {
        return $"Sala #{Numero} [{Tipo}] - Capacidad: {Capacidad} | Ocupados: {Pacientes.Count}";
    }
}