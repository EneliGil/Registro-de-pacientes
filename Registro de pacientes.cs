using System;
using System.Collections.Generic;

namespace Pacientes
{
    // Representa a un paciente dental
    public class PacienteDental
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public int Edad { get; set; }
        public string Genero { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string TratamientoDental { get; set; } = "";

        public PacienteDental(int id, string nombre, int edad, string genero, string telefono, string tratamiento)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
            Genero = genero;
            Telefono = telefono;
            TratamientoDental = tratamiento;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Género: {Genero}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Tratamiento dental: {TratamientoDental}");
            Console.WriteLine();
        }
    }

    // Maneja la lista de pacientes
    public class RegistroPacientes
    {
        private List<PacienteDental> listaPacientes = new List<PacienteDental>();

        public void AgregarPaciente(PacienteDental paciente)
        {
            listaPacientes.Add(paciente);
            Console.WriteLine("Paciente registrado correctamente.");
        }

        public void MostrarPacientes()
        {
            if (listaPacientes.Count == 0)
            {
                Console.WriteLine("No hay pacientes registrados.");
                return;
            }

            Console.WriteLine("Lista de pacientes dentales:");
            foreach (var paciente in listaPacientes)
            {
                paciente.MostrarInformacion();
            }
        }

        public void BuscarPorNombre(string nombre)
        {
            var encontrado = listaPacientes.Find(
                p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)
            );

            if (encontrado != null)
                encontrado.MostrarInformacion();
            else
                Console.WriteLine("Paciente no encontrado.");
        }
    }

    // Punto de entrada
    public class Program
    {
        static void Main(string[] args)
        {
            RegistroPacientes registro = new RegistroPacientes();
            int opcion;

            do
            {
                Console.WriteLine("*<<<< SISTEMA DE REGISTRO DE PACIENTES DENTALES >>>>*");
                Console.WriteLine("1. Registrar paciente");
                Console.WriteLine("2. Mostrar pacientes");
                Console.WriteLine("3. Buscar paciente");
                Console.WriteLine("4. Salir");
                Console.Write("Elija una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción no válida.");
                    continue;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Edad: ");
                        int edad = int.Parse(Console.ReadLine());

                        Console.Write("Género: ");
                        string genero = Console.ReadLine();

                        Console.Write("Teléfono: ");
                        string telefono = Console.ReadLine();

                        Console.Write("Tratamiento dental: ");
                        string tratamiento = Console.ReadLine();

                        PacienteDental nuevoPaciente = new PacienteDental(id, nombre, edad, genero, telefono, tratamiento);
                        registro.AgregarPaciente(nuevoPaciente);
                        break;

                    case 2:
                        registro.MostrarPacientes();
                        break;

                    case 3:
                        Console.Write("Ingrese el nombre del paciente: ");
                        string buscar = Console.ReadLine();
                        registro.BuscarPorNombre(buscar);
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 4);
        }
    }
}
