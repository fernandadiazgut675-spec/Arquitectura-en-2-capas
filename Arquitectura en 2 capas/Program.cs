using Arquitectura_en_2_capas.Data;
using Arquitectura_en_2_capas.Models;


namespace Arquitectura_en_2_capas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var repo = new AlumnoRepository();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Gestión de Alumnos - Arquitectura en 2 capas");
                Console.WriteLine("1) Agregar alumno");
                Console.WriteLine("2) Listar alumnos");
                Console.WriteLine("3) Buscar por matrícula");
                Console.WriteLine("4) Salir");
                Console.Write("Opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        AgregarAlumno(repo);
                        break;
                    case "2":
                        ListarAlumnos(repo);
                        break;
                    case "3":
                        BuscarAlumno(repo);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Pulsa una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void AgregarAlumno(AlumnoRepository repo)
        {
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine() ?? string.Empty;
            Console.Write("Matrícula: ");
            var matricula = Console.ReadLine() ?? string.Empty;

            var alumno = new Alumno { Name = nombre, Matricula = matricula };
            repo.Agregar(alumno);

            Console.WriteLine("Alumno agregado. Pulsa una tecla para continuar...");
            Console.ReadKey();
        }

        private static void ListarAlumnos(AlumnoRepository repo)
        {
            var lista = repo.ObtenerTodos();
            if (lista.Count == 0)
            {
                Console.WriteLine("No hay alumnos registrados.");
            }
            else
            {
                Console.WriteLine("Alumnos:");
                for (int i = 0; i < lista.Count; i++)
                {
                    var a = lista[i];
                    Console.WriteLine($"{i + 1}. {a.Name} - {a.Matricula}");
                }
            }
            Console.WriteLine("Pulsa una tecla para continuar...");
            Console.ReadKey();
        }

        private static void BuscarAlumno(AlumnoRepository repo)
        {
            Console.Write("Matrícula a buscar: ");
            var matricula = Console.ReadLine() ?? string.Empty;
            var encontrado = repo.BuscarMatricula(matricula);
            if (encontrado is null)
            {
                Console.WriteLine("No se encontró ningún alumno con esa matrícula.");
            }
            else
            {
                Console.WriteLine($"Encontrado: {encontrado.Name} - {encontrado.Matricula}");
            }
            Console.WriteLine("Pulsa una tecla para continuar...");
            Console.ReadKey();
        }
    }
}   