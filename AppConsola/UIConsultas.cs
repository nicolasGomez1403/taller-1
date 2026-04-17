// AppConsola/UIConsultas.cs
using Hospital;
using System;

namespace AppConsola;

public static class UIConsultas
{
    public static void MostrarMenu()
    {
        string menu = """
            ========================================
            GESTIÓN DE CONSULTAS
            ========================================
            1. Crear Consulta
            2. Listar Consultas
            3. Pagar Consulta
            4. Eliminar Consulta
            5. Salir
            ----------------------------------------
            Ingrese una opción: 
            """;

        do
        {
            Console.Clear();
            Console.Write(menu);
            var opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CrearConsulta();
                    break;
                case "2":
                    ListarConsultas();
                    break;
                case "3":
                    PagarConsulta();
                    break;
                case "4":
                    EliminarConsulta();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Escoja una opción válida. ENTER...");
                    Console.ReadLine();
                    break;
            }
        } while (true);
    }

    private static void CrearConsulta()
    {
        if (Repositorio.Pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados. ENTER...");
            Console.ReadLine();
            return;
        }
        if (Repositorio.Medicos.Count == 0)
        {
            Console.WriteLine("No hay médicos registrados. ENTER...");
            Console.ReadLine();
            return;
        }

        // Seleccionar paciente
        Console.WriteLine("Seleccione paciente:");
        for (int i = 0; i < Repositorio.Pacientes.Count; i++)
            Console.WriteLine($"{i + 1}. {Repositorio.Pacientes[i]}");
        Console.Write("Opción: ");
        if (!int.TryParse(Console.ReadLine(), out var pidx) || pidx < 1 || pidx > Repositorio.Pacientes.Count)
        {
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            return;
        }
        var paciente = Repositorio.Pacientes[pidx - 1];

        // Seleccionar médico
        Console.WriteLine("Seleccione médico:");
        for (int i = 0; i < Repositorio.Medicos.Count; i++)
            Console.WriteLine($"{i + 1}. {Repositorio.Medicos[i]}");
        Console.Write("Opción: ");
        if (!int.TryParse(Console.ReadLine(), out var midx) || midx < 1 || midx > Repositorio.Medicos.Count)
        {
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            return;
        }
        var medico = Repositorio.Medicos[midx - 1];

        Console.Write("Diagnóstico: ");
        var diag = Console.ReadLine() ?? string.Empty;

        // Medicamento (COMPOSICIÓN)
        Medicamento? med = null;
        Console.Write("¿Recetar medicamento? (s/n): ");
        if (Console.ReadLine()?.ToLower() == "s")
        {
            Console.Write("Nombre del medicamento: ");
            var mNombre = Console.ReadLine() ?? string.Empty;
            Console.Write("Dosis: ");
            double.TryParse(Console.ReadLine(), out var dosis);
            Console.Write("Unidad (mg/ml/g): ");
            var unidad = Console.ReadLine() ?? "mg";
            med = new Medicamento(mNombre, dosis, unidad);
        }

        var consulta = new Consulta(paciente, medico, diag, med)
        {
            Id = Repositorio.NuevoIdConsulta()
        };
        Repositorio.Consultas.Add(consulta);
        CsvService.GuardarConsultas();
        Console.WriteLine($"Consulta #{consulta.Id} creada. Costo: ${consulta.CalcularCosto():N0}. ENTER...");
        Console.ReadLine();
    }

    private static void ListarConsultas()
    {
        Console.Clear();
        Console.WriteLine("=== CONSULTAS ===");
        if (Repositorio.Consultas.Count == 0)
        {
            Console.WriteLine("No hay consultas registradas.");
        }
        else
        {
            foreach (var c in Repositorio.Consultas)
                Console.WriteLine(c);
        }
        Console.WriteLine("\nENTER...");
        Console.ReadLine();
    }

    private static void PagarConsulta()
    {
        Console.WriteLine("Seleccione consulta a pagar:");
        for (int i = 0; i < Repositorio.Consultas.Count; i++)
        {
            var c = Repositorio.Consultas[i];
            Console.WriteLine($"{i + 1}. {c.ElPaciente.Nombre} - {c.ElMedico.Nombre} - {(c.Pagada ? "Pagada" : "Pendiente")}");
        }
        Console.Write("Opción: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > Repositorio.Consultas.Count)
        {
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            return;
        }

        var consulta = Repositorio.Consultas[idx - 1];
        if (consulta.Pagada)
        {
            Console.WriteLine("La consulta ya fue pagada. ENTER...");
            Console.ReadLine();
            return;
        }

        consulta.Pagar();
        CsvService.GuardarConsultas();
        Console.WriteLine($"Pago registrado. {consulta.ObtenerDescripcionPago()}. ENTER...");
        Console.ReadLine();
    }

    private static void EliminarConsulta()
    {
        Console.WriteLine("Seleccione consulta a eliminar:");
        for (int i = 0; i < Repositorio.Consultas.Count; i++)
        {
            var c = Repositorio.Consultas[i];
            Console.WriteLine($"{i + 1}. #{c.Id} {c.ElPaciente.Nombre} - {c.ElMedico.Nombre}");
        }
        Console.Write("Opción: ");
        if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > Repositorio.Consultas.Count)
        {
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            return;
        }

        Repositorio.Consultas.RemoveAt(idx - 1);
        CsvService.GuardarConsultas();
        Console.WriteLine("Consulta eliminada. ENTER...");
        Console.ReadLine();
    }
}