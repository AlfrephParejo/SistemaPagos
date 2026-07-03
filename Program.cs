



using SistemaPagos.Helpers;
using SistemaPagos.Models;
using SistemaPagos.Services;


EstudianteService estudianteService = new();
PagoService pagoService = new();


bool continuar = true;

while (continuar)
{
    Console.Clear();

    Console.WriteLine("=================================");
    Console.WriteLine("      SISTEMA DE PAGOS           ");
    Console.WriteLine("=================================");
    Console.WriteLine("1. Registrar estudiantes");
    Console.WriteLine("2. Listar estudiantes");
    Console.WriteLine("3. registrar Pago");
    Console.WriteLine("4. Consultar Pagos");
    Console.WriteLine("5. Reporte de Ingresos");
    Console.WriteLine();
    Console.WriteLine("0. Salir");
    Console.WriteLine();

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            {
                Console.WriteLine("===Registrar Estudiante====");

                Estudiante estudiante = new Estudiante();

                estudiante.Nombre =
                        Utilidades.LeerTexto("Nombre: ");

                estudiante.Apellido =
                        Utilidades.LeerTexto("Apellido: ");


                estudianteService.Agregar(estudiante);


                Console.WriteLine("Estudiante registrado.");

                Console.ReadKey();
                break;
            }
        case "2":
            {
                Console.WriteLine("===Lista de estudiantes===");

                var estudiantes = estudianteService.ObtenerTodos();

                foreach (var e in estudiantes)
                {
                    Console.WriteLine($"\n ID: {e.Id}\n Nombre: {e.Nombre}\n Apellido: {e.Apellido}");

                }

                Console.ReadKey();
                break;
            }

        case "3":
            {
                Console.WriteLine("===Registrar Pago====");
                var listaEstudiantes = estudianteService.ObtenerTodos();

                foreach (var e in listaEstudiantes)
                {
                    Console.WriteLine($"{e.Id} - {e.Nombre} {e.Apellido}");

                }

                int estudianteId = int.Parse(Utilidades.LeerTexto("Seleccione estudiante: "));


                var estudianteSeleccionado =
                    estudianteService.ObtenerPorId(estudianteId);


                if (estudianteSeleccionado == null)
                {
                    Console.WriteLine("Estudiante no encontrado.");
                    Console.ReadKey();
                    break;

                }

                decimal valor =
                    decimal.Parse(Utilidades.LeerTexto($"Valor: "));

                string concepto =
                    Utilidades.LeerTexto("Concepto: ");

                Pago pago = new Pago
                {
                    EstudianteId = estudianteId,
                    Valor = valor,
                    Concepto = concepto,
                    FechaPago = DateTime.Now
                };

                pagoService.Agregar(pago);

                Console.WriteLine("Pago registrado correctamente.");

                Console.ReadKey();

                break;
            }
        case "4":

            {
                Console.WriteLine("===Pagos====");

                var ListaPagos = pagoService.ObtenerTodos();

                foreach (var itemPago in ListaPagos)
                {
                    var itemEstudiante = estudianteService.ObtenerPorId(itemPago.EstudianteId);


                    Console.WriteLine("--------------------------------");
                    Console.WriteLine($"Estudiante : {itemEstudiante.Nombre} {itemEstudiante.Apellido}");
                    Console.WriteLine($"Valor      : ${itemPago.Valor:N0} ");
                    Console.WriteLine($"Concepto   : {itemPago.Concepto}");
                    Console.WriteLine($"Fecha      : {itemPago.FechaPago}");
                }

                Console.ReadKey();

                break;
            }


        case "5":

            var listaPagos = pagoService.ObtenerTodos();

            if (listaPagos.Count == 0)
            {
                Console.WriteLine("No hay pagos registrados");
                Console.ReadKey();
                break;

            }

            decimal total = pagoService.ObtenerTotalIngresos();

            Console.WriteLine("===============================");
            Console.WriteLine("   REPORTE DE INGRESOS");
            Console.WriteLine("===============================");
            Console.WriteLine($"Total recaudado: ${total:N0}");
            Console.WriteLine($"Cantidad de pagos: {listaPagos.Count}");
            Console.ReadKey();

            break;

        case "0":
            continuar = false;
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;



    }

}