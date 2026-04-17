// AppConsola/UIMedicos.cs
using Hospital;
using System;

namespace AppConsola;

public static class UIMedicos
{
    public static void MostrarMenu()
    {
        string menu = """
            ========================================
            GESTIÓN DE MÉDICOS
            ========================================
            1. Registrar Médico
            2. Listar Médicos
            3. Buscar Médico
            4. Eliminar Médico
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
                    RegistrarMedico();
                    break;
                case "2":
                    ListarMedicos();
                    break;
                case "3":
                    BuscarMedico();
                    break;
                case "4":
                    EliminarMedico();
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

    private static void RegistrarMedico()
    {
        Console.Write("Id (numérico): ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        if (Repositorio.Medicos.Find(x => x.Id == id) != null)
        {
            Console.WriteLine("Ya existe un médico con ese Id. ENTER...");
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

        Console.Write("Especialidad: ");
        var esp = Console.ReadLine() ?? string.Empty;

        Console.Write("Número de registro médico: ");
        var reg = Console.ReadLine() ?? string.Empty;

        var medico = new Medico(id, nombre, edad, tel, esp, reg);
        Repositorio.Medicos.Add(medico);
        CsvService.GuardarMedicos();
        Console.WriteLine("Médico registrado. ENTER...");
        Console.ReadLine();
    }

    private static void ListarMedicos()
    {
        Console.Clear();
        Console.WriteLine("=== MÉDICOS REGISTRADOS ===");
        if (Repositorio.Medicos.Count == 0)
        {
            Console.WriteLine("No hay médicos registrados.");
        }
        else
        {
            foreach (var m in Repositorio.Medicos)
                Console.WriteLine(m);
        }
        Console.WriteLine("\nENTER...");
        Console.ReadLine();
    }

    private static void BuscarMedico()
    {
        Console.Write("Id del médico a buscar: ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        var m = Repositorio.Medicos.Find(x => x.Id == id);
        if (m == null)
        {
            Console.WriteLine("Médico no encontrado. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"\n{m}");
        Console.WriteLine("ENTER...");
        Console.ReadLine();
    }

    private static void EliminarMedico()
    {
        Console.Write("Id del médico a eliminar: ");
        if (!long.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("Id inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        var m = Repositorio.Medicos.Find(x => x.Id == id);
        if (m == null)
        {
            Console.WriteLine("Médico no encontrado. ENTER...");
            Console.ReadLine();
            return;
        }

        Repositorio.Medicos.Remove(m);
        CsvService.GuardarMedicos();
        Console.WriteLine("Médico eliminado. ENTER...");
        Console.ReadLine();
    }
}