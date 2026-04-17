// Hospital/Models/Consulta.cs
namespace Hospital;

// ASOCIACIÓN: Consulta tiene referencia a Medico y Paciente
// COMPOSICIÓN: Consulta contiene Medicamento (si el medicamento se elimina, la consulta lo pierde)
// INTERFAZ: implementa IPagable
public class Consulta : IPagable
{
    public int Id { get; set; }
    public Paciente ElPaciente { get; set; }       // ASOCIACIÓN con Paciente
    public Medico ElMedico { get; set; }            // ASOCIACIÓN con Medico
    public DateTime Fecha { get; set; }
    public string Diagnostico { get; set; }
    public bool Pagada { get; set; }
    public DateTime? FechaPago { get; set; }

    // COMPOSICIÓN: el Medicamento recetado pertenece exclusivamente a esta Consulta
    public Medicamento? MedicamentoRecetado { get; set; }

    public Consulta(Paciente paciente, Medico medico, string diagnostico, Medicamento? medicamento = null)
    {
        ElPaciente = paciente;
        ElMedico = medico;
        Diagnostico = diagnostico;
        Fecha = DateTime.Now;
        Pagada = false;
        MedicamentoRecetado = medicamento;
    }

    // INTERFAZ IPagable
    public double CalcularCosto()
    {
        double base_ = 80000;
        if (ElMedico.Especialidad.ToLower().Contains("cirujano")) base_ = 200000;
        else if (ElMedico.Especialidad.ToLower().Contains("especialista")) base_ = 150000;
        return base_;
    }

    public string ObtenerDescripcionPago()
    {
        return Pagada
            ? $"Consulta #{Id} pagada el {FechaPago:dd/MM/yyyy} - ${CalcularCosto():N0}"
            : $"Consulta #{Id} pendiente de pago - ${CalcularCosto():N0}";
    }

    public void Pagar()
    {
        Pagada = true;
        FechaPago = DateTime.Now;
    }

    public override string ToString()
    {
        string estado = Pagada ? $"Pagada ({FechaPago:dd/MM/yyyy})" : "Pendiente";
        string med = MedicamentoRecetado != null ? $" | Med: {MedicamentoRecetado}" : "";
        return $"#{Id} [{Fecha:dd/MM/yyyy}] Paciente: {ElPaciente.Nombre} - Médico: {ElMedico.Nombre} ({ElMedico.Especialidad}){med} | Dx: {Diagnostico} | Estado: {estado}";
    }
}