// AppConsola/UIPacientes.cs
using Hospital;
using System;

namespace AppConsola;

public static class UIPacientes
{
    public static void MostrarMenu()
    {
        string menu = """
            ========================================
            GESTIÓN DE PACIENTES
            ========================================
            1. Registrar Paciente
            2. Listar Pacientes
            3. Buscar Paciente
            4. Eliminar Paciente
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
                    RegistrarPaciente();
                    break;
                case "2":
                    ListarPacientes();
                    break;
                case "3":
                    BuscarPaciente();
                    break;
                case "4":
                    EliminarPaciente();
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

    private static void RegistrarPaciente()
    {
        Console.Write("Id (numérico): ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        if (Repositorio.Pacientes.Find(x => x.Id == id) != null)
        {
            Console.WriteLine("Ya existe un paciente con ese Id. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.Write("Nombre: ");
        var nombre = Console.ReadLine() ?? string.Empty;

        Console.Write("Edad: ");
        if (!int.TryParse(Console.ReadLine(), out var edad))
        {
            Console.WriteLine("Edad inválida. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.Write("Teléfono: ");
        var tel = Console.ReadLine() ?? string.Empty;

        Console.Write("Tipo de sangre (Ej: O+): ");
        var sangre = Console.ReadLine() ?? string.Empty;

        Console.Write("EPS: ");
        var eps = Console.ReadLine() ?? string.Empty;

        var paciente = new Paciente(id, nombre, edad, tel, sangre, eps);
        Repositorio.Pacientes.Add(paciente);
        CsvService.GuardarPacientes();
        Console.WriteLine("Paciente registrado. ENTER...");
        Console.ReadLine();
    }

    private static void ListarPacientes()
    {
        Console.Clear();
        Console.WriteLine("=== PACIENTES REGISTRADOS ===");
        if (Repositorio.Pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
        }
        else
        {
            foreach (var p in Repositorio.Pacientes)
                Console.WriteLine(p);
        }
        Console.WriteLine("\nENTER...");
        Console.ReadLine();
    }

    private static void BuscarPaciente()
    {
        Console.Write("Id del paciente a buscar: ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        var p = Repositorio.Pacientes.Find(x => x.Id == id);
        if (p == null)
        {
            Console.WriteLine("Paciente no encontrado. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"\n{p}");
        Console.WriteLine("ENTER...");
        Console.ReadLine();
    }

    private static void EliminarPaciente()
    {
        Console.Write("Id del paciente a eliminar: ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        var p = Repositorio.Pacientes.Find(x => x.Id == id);
        if (p == null)
        {
            Console.WriteLine("Paciente no encontrado. ENTER...");
            Console.ReadLine();
            return;
        }

        Repositorio.Pacientes.Remove(p);
        CsvService.GuardarPacientes();
        Console.WriteLine("Paciente eliminado. ENTER...");
        Console.ReadLine();
    }
}