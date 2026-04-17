// Hospital/Repositorio.cs
namespace Hospital;

public static class Repositorio
{
    public static List<Paciente> Pacientes { get; set; } = new();
    public static List<Medico> Medicos { get; set; } = new();
    public static List<Consulta> Consultas { get; set; } = new();
    public static List<Sala> Salas { get; set; } = new();

    private static int _consultaCounter = 1;

    public static int NuevoIdConsulta() => _consultaCounter++;
}