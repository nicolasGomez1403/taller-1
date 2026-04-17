// Hospital/Services/CsvService.cs
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace Hospital;

public static class CsvService
{
    private static readonly string _dir = "data";

    static CsvService()
    {
        Directory.CreateDirectory(_dir);
    }

    // ─── PACIENTES ───────────────────────────────────────────────────
    public static void GuardarPacientes()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true };
        using var writer = new StreamWriter(Path.Combine(_dir, "pacientes.csv"));
        using var csv = new CsvWriter(writer, config);
        csv.WriteRecords(Repositorio.Pacientes.Select(p => new
        {
            p.Id, p.Nombre, p.Edad, p.Telefono, p.TipoSangre, p.Eps
        }));
    }

    public static void CargarPacientes()
    {
        var path = Path.Combine(_dir, "pacientes.csv");
        if (!File.Exists(path)) return;
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = csv.GetRecords<dynamic>().ToList();
        foreach (var r in records)
        {
            Repositorio.Pacientes.Add(new Paciente(
                long.Parse(r.Id), r.Nombre, int.Parse(r.Edad),
                r.Telefono, r.TipoSangre, r.Eps));
        }
    }

    // ─── MÉDICOS ─────────────────────────────────────────────────────
    public static void GuardarMedicos()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true };
        using var writer = new StreamWriter(Path.Combine(_dir, "medicos.csv"));
        using var csv = new CsvWriter(writer, config);
        csv.WriteRecords(Repositorio.Medicos.Select(m => new
        {
            m.Id, m.Nombre, m.Edad, m.Telefono, m.Especialidad, m.NumRegistro
        }));
    }

    public static void CargarMedicos()
    {
        var path = Path.Combine(_dir, "medicos.csv");
        if (!File.Exists(path)) return;
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = csv.GetRecords<dynamic>().ToList();
        foreach (var r in records)
        {
            Repositorio.Medicos.Add(new Medico(
                long.Parse(r.Id), r.Nombre, int.Parse(r.Edad),
                r.Telefono, r.Especialidad, r.NumRegistro));
        }
    }

    // ─── CONSULTAS ───────────────────────────────────────────────────
    public static void GuardarConsultas()
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture) { HasHeaderRecord = true };
        using var writer = new StreamWriter(Path.Combine(_dir, "consultas.csv"));
        using var csv = new CsvWriter(writer, config);
        csv.WriteRecords(Repositorio.Consultas.Select(c => new
        {
            c.Id,
            PacienteId = c.ElPaciente.Id,
            MedicoId = c.ElMedico.Id,
            Fecha = c.Fecha.ToString("yyyy-MM-dd HH:mm"),
            c.Diagnostico,
            c.Pagada,
            FechaPago = c.FechaPago.HasValue ? c.FechaPago.Value.ToString("yyyy-MM-dd HH:mm") : "",
            MedNombre = c.MedicamentoRecetado?.Nombre ?? "",
            MedDosis = c.MedicamentoRecetado?.Dosis.ToString() ?? "",
            MedUnidad = c.MedicamentoRecetado?.Unidad ?? ""
        }));
    }

    public static void CargarConsultas()
    {
        var path = Path.Combine(_dir, "consultas.csv");
        if (!File.Exists(path)) return;
        using var reader = new StreamReader(path);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = csv.GetRecords<dynamic>().ToList();
        foreach (var r in records)
        {
            var paciente = Repositorio.Pacientes.Find(p => p.Id == long.Parse(r.PacienteId));
            var medico = Repositorio.Medicos.Find(m => m.Id == long.Parse(r.MedicoId));
            if (paciente == null || medico == null) continue;

            Medicamento? med = null;
            if (!string.IsNullOrEmpty(r.MedNombre))
                med = new Medicamento(r.MedNombre, double.Parse(r.MedDosis), r.MedUnidad);

            var consulta = new Consulta(paciente, medico, r.Diagnostico, med)
            {
                Id = int.Parse(r.Id),
                Fecha = DateTime.Parse(r.Fecha),
                Pagada = bool.Parse(r.Pagada),
                FechaPago = string.IsNullOrEmpty(r.FechaPago) ? null : DateTime.Parse(r.FechaPago)
            };
            Repositorio.Consultas.Add(consulta);
        }
    }

    public static void GuardarTodo()
    {
        GuardarPacientes();
        GuardarMedicos();
        GuardarConsultas();
    }

    public static void CargarTodo()
    {
        CargarPacientes();
        CargarMedicos();
        CargarConsultas();
    }
}