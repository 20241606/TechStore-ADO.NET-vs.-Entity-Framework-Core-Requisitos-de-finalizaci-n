int opcion = -1;

do
{
    Console.Clear();

    Console.WriteLine("====================================");
    Console.WriteLine("          TECHSTORE SYSTEM");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Operaciones con ADO.NET");
    Console.WriteLine("2. Operaciones con EF Core");
    Console.WriteLine("3. Pruebas de rendimiento");
    Console.WriteLine("4. Prueba de Rollback");
    Console.WriteLine("0. Salir");
    Console.WriteLine("====================================");
    Console.Write("Seleccione una opcion: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        opcion = -1;
    }

    switch (opcion)
    {
        case 1:
            MenuAdo.Mostrar();
            break;

        case 2:
            MenuEf.Mostrar();
            break;

        case 3:
            Console.Clear();
            PruebasRendimiento.EjecutarTodas();
            break;
        case 4:
            Console.Clear();
            PruebasRendimiento.ProbarRollback();
            break;
        case 0:
            Console.WriteLine("Gracias por utilizar TechStore.");
            break;

        default:
            Console.WriteLine("Opcion no valida.");
            break;
    }

    if (opcion != 0)
    {
        Console.WriteLine("\nPresione ENTER para continuar...");
        Console.ReadLine();
    }

} while (opcion != 0);