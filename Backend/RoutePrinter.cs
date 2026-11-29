using System.Globalization;

namespace Backend;

public static class RoutePrinter
{
    public static double Print(
        List<Stop> route,
        RoutePlanner planner,
        Graph<string> city,
        string start)
    {
        string current = start;
        double total = 0;
        int number = 0;
        int i = 0;

        using var writer = new StreamWriter("route.txt");

        writer.WriteLine(
            "order,location,action,package,meters");

        while (i < route.Count)
        {
            string location = route[i].Location;

            var tasks = new List<Stop>();

            while (i < route.Count &&
                   route[i].Location == location)
            {
                tasks.Add(route[i]);
                i++;
            }

            var path = planner.PathBetween(
                current, location);

            double meters = 0;

            for (int j = 0; j < path.Count - 1; j++)
            {
                var edge = city.GetNeighbors(path[j])
                    .First(e => e.To == path[j + 1]);

                meters += edge.Weight;
            }

            total += meters;
            number++;

            string actions = string.Join("; ",
                tasks.Select(task =>
                    task.Kind == StopKind.Pickup
                    ? $"recoger paquete {task.PackageId}"
                    : $"entregar paquete {task.PackageId}"));

            if (current == location)
            {
                Console.WriteLine(
                    $"{number}. En {location}: {actions}.");
            }
            else
            {
                Console.WriteLine(
                    $"{number}. Ir de {current} a {location} " +
                    $"({meters:0.##} m): {actions}.");

                Console.WriteLine(
                    $"   Camino: {string.Join(" -> ", path)}");
            }

            for (int j = 0; j < tasks.Count; j++)
            {
                var task = tasks[j];

                string distance = (j == 0 ? meters : 0)
                    .ToString(CultureInfo.InvariantCulture);

                writer.WriteLine(
                    $"{number},{location},{task.Kind}," +
                    $"{task.PackageId},{distance}");
            }

            current = location;
        }

        return total;
    }
}
