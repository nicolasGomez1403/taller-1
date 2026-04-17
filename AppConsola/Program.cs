// AppConsola/Program.cs
using AppConsola;
using Hospital;

// Cargar datos persistidos al iniciar
CsvService.CargarTodo();

string menu = """
    ╔══════════════════════════════════════╗
    ║     SISTEMA DE GESTIÓN HOSPITALARIA  ║
    ╚══════════════════════════════════════╝
    1. Gestión de Pacientes
    2. Gestión de Médicos
    3. Gestión de Consultas
    4. Gestión de Salas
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
            UIPacientes.MostrarMenu();
            break;
        case "2":
            UIMedicos.MostrarMenu();
            break;
        case "3":
            UIConsultas.MostrarMenu();
            break;
        case "4":
            UISalas.MostrarMenu();
            break;
        case "5":
            CsvService.GuardarTodo();
            Console.WriteLine("¡Hasta luego!");
            return;
        default:
            Console.WriteLine("Opción inválida. ENTER...");
            Console.ReadLine();
            break;
    }
} while (true);