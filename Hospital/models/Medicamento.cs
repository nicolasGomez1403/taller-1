// Hospital/Models/Medicamento.cs
namespace Hospital;

// COMPOSICIÓN: Medicamento pertenece completamente a una Consulta
public class Medicamento
{
    public string Nombre { get; set; }
    public double Dosis { get; set; }
    public string Unidad { get; set; }

    public Medicamento(string nombre, double dosis, string unidad)
    {
        Nombre = nombre;
        Dosis = dosis;
        Unidad = unidad;
    }

    public override string ToString()
    {
        return $"{Nombre} {Dosis}{Unidad}";
    }
}