Sistema de Gestión Hospitalaria

Descripción

Este proyecto es una aplicación de consola desarrollada en C# que permite gestionar las operaciones básicas de un hospital:

* Registro de pacientes y médicos
* Creación de consultas médicas
* Asignación de pacientes a salas
* Gestión de medicamentos
* Persistencia de datos en archivos CSV


Conceptos POO implementados

* **Herencia**
  `Paciente` y `Medico` heredan de `Persona`

* **Asociación**
  `Consulta` se relaciona con `Paciente` y `Medico`

* **Agregación**
  `Sala` contiene una lista de `Paciente`

* **Composición**
  `Consulta` contiene `Medicamento`

* **Interfaz**
  `Consulta` implementa `IPagable`


📂Estructura del proyecto

Hospital_Tarea/
├── Hospital/
│   ├── Models/
│   ├── Services/
│   └── Repositorio.cs
│
├── AppConsola/
│   ├── Program.cs
│   ├── UIPacientes.cs
│   ├── UIMedicos.cs
│   ├── UIConsultas.cs
│   └── UISalas.cs


Requisitos

* .NET SDK 6 o superior
* VS Code o Visual Studio



Ejecución

cd AppConsola
dotnet run


Persistencia

Los datos se guardan automáticamente en archivos CSV usando CsvHelper.


Autor

* Nicolás Gómez Olea
