// AppConsola/UISalas.cs
using Hospital;
using System;

namespace AppConsola;

public static class UISalas
{
    public static void MostrarMenu()
    {
        string menu = """
            ========================================
            GESTIÓN DE SALAS
            ========================================
            1. Registrar Sala
            2. Listar Salas
            3. Asignar Paciente a Sala
            4. Eliminar Sala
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
                    RegistrarSala();
                    break;
                case "2":
                    ListarSalas();
                    break;
                case "3":
                    AsignarPaciente();
                    break;
                case "4":
                    EliminarSala();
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

    private static void RegistrarSala()
    {
        Console.Write("Número de sala: ");
        if (!int.TryParse(Console.ReadLine(), out var num))
        {
            Console.WriteLine("Número inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        if (Repositorio.Salas.Find(s => s.Numero == num) != null)
        {
            Console.WriteLine("Ya existe una sala con ese número. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.Write("Tipo (Urgencias/Cirugía/General/UCI): ");
        var tipo = Console.ReadLine() ?? string.Empty;

        Console.Write("Capacidad: ");
        if (!int.TryParse(Console.ReadLine(), out var cap))
        {
            Console.WriteLine("Capacidad inválida. ENTER...");
            Console.ReadLine();
            return;
        }

        Repositorio.Salas.Add(new Sala(num, tipo, cap));
        Console.WriteLine("Sala registrada. ENTER...");
        Console.ReadLine();
    }

    private static void ListarSalas()
    {
        Console.Clear();
        Console.WriteLine("=== SALAS DEL HOSPITAL ===");
        if (Repositorio.Salas.Count == 0)
        {
            Console.WriteLine("No hay salas registradas.");
        }
        else
        {
            foreach (var s in Repositorio.Salas)
            {
                Console.WriteLine(s);
                if (s.Pacientes.Count > 0)
                    foreach (var p in s.Pacientes)
                        Console.WriteLine($"   -> {p.Nombre}");
            }
        }
        Console.WriteLine("\nENTER...");
        Console.ReadLine();
    }

    private static void AsignarPaciente()
    {
        if (Repositorio.Salas.Count == 0)
        {
            Console.WriteLine("No hay salas registradas. ENTER...");
            Console.ReadLine();
            return;
        }
        if (Repositorio.Pacientes.Count == 0)
        {
            Console.WriteLine("No hay pacientes registrados. ENTER...");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Seleccione sala:");
        for (int i = 0; i < Repositorio.Salas.Count; i++)
            Console.WriteLine($"{i + 1}. {Repositorio.Salas[i]}");
        Console.Write("Opción: ");
        if (!int.TryParse(Console.ReadLine(), out var sidx) || sidx < 1 || sidx > Repositorio.Salas.Count)
        {
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            return;
        }
        var sala = Repositorio.Salas[sidx - 1];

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

        bool ok = sala.AgregarPaciente(paciente);
        Console.WriteLine(ok ? "Paciente asignado a la sala. ENTER..." : "Sala llena. ENTER...");
        Console.ReadLine();
    }

    private static void EliminarSala()
    {
        Console.Write("Número de sala a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out var num))
        {
            Console.WriteLine("Número inválido. ENTER...");
            Console.ReadLine();
            return;
        }

        var s = Repositorio.Salas.Find(x => x.Numero == num);
        if (s == null)
        {
            Console.WriteLine("Sala no encontrada. ENTER...");
            Console.ReadLine();
            return;
        }

        Repositorio.Salas.Remove(s);
        Console.WriteLine("Sala eliminada. ENTER...");
        Console.ReadLine();
    }
}