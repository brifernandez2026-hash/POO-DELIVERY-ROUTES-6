using Backend;
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

try
{
    string cityPath;
    string packagesPath;
    string start;

    if (args.Length == 3)
    {
        cityPath = args[0];
        packagesPath = args[1];
        start = args[2];
    }
    else if (args.Length == 0)
    {
        Console.Write("Archivo de la ciudad: ");
        cityPath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Archivo de paquetes: ");
        packagesPath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Posicion inicial: ");
        start = Console.ReadLine()?.Trim() ?? "";
    }
    else
    {
        throw new ArgumentException(
            "Usage: dotnet run -- city.txt packages.txt D");
    }

    var (city, streets, oneWay) = CityFile.Load(cityPath);

    var packages = PackageFile.Load(packagesPath, city);

    if (!city.ContainsVertex(start))
        throw new ArgumentException(
            $"Unknown starting location: {start}");

    var timer = Stopwatch.StartNew();

    var planner = new RoutePlanner(city, packages, start);

    var route = planner.Plan();

    timer.Stop();

    if (!planner.IsValid(route))
        throw new InvalidOperationException(
            "Invalid route.");

    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine("         DELIVERY ROUTES");
    Console.WriteLine("====================================");

    Console.WriteLine($"Posicion inicial: {start}");

    Console.WriteLine(
        $"Paquetes: {packages.Count} | " +
        $"Ubicaciones: {city.VertexCount} | " +
        $"Calles: {streets} ({oneWay} de un solo sentido)");

    Console.WriteLine();

    double total = RoutePrinter.Print(
        route, planner, city, start);

    double verifiedTotal = planner.TotalDistance(route);

    if (Math.Abs(total - verifiedTotal) > 0.000001)
        throw new InvalidOperationException(
            "Distance verification failed.");

    Console.WriteLine();
    Console.WriteLine("====================================");
    Console.WriteLine("          RESULTADOS FINALES");
    Console.WriteLine("====================================");

    Console.WriteLine(
        "Todos los paquetes fueron recogidos y entregados.");

    Console.WriteLine("Validacion: satisfactoria.");

    Console.WriteLine($"Tareas completadas: {route.Count}");

    Console.WriteLine(
        $"Ruta inicial: {planner.GreedyDistance / 1000:F2} km");

    Console.WriteLine(
        $"Recorrido total: {total / 1000:F2} km");

    Console.WriteLine(
        $"Distancia ahorrada: " +
        $"{(planner.GreedyDistance - total) / 1000:F2} km");

    Console.WriteLine(
        $"Tiempo de ejecucion: {timer.Elapsed.TotalSeconds:F3} s");

    Console.WriteLine("Ruta exportada a route.txt");
    Console.WriteLine("====================================");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    Environment.ExitCode = 1;
}
