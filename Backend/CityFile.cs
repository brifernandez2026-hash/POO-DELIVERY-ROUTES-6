using System.Globalization;

namespace Backend;

public static class CityFile
{
    public static (Graph<string> Graph, int Streets, int OneWay)
        Load(string path)
    {
        var graph = new Graph<string>(directed: true);
        var streets = new HashSet<(string, string)>();

        int lineNumber = 0;
        int oneWayCount = 0;

        foreach (string rawLine in File.ReadLines(path))
        {
            lineNumber++;
            string line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith("#"))
                continue;

            string[] parts = line.Split(',')
                .Select(p => p.Trim()).ToArray();

            if (parts.Length != 4)
                throw new FormatException(
                    $"City line {lineNumber}: Invalid format.");

            string from = parts[0];
            string to = parts[1];

            if (from.Length == 0 || to.Length == 0)
                throw new FormatException(
                    $"City line {lineNumber}: Invalid location.");

            if (!double.TryParse(parts[2],
                NumberStyles.Float, CultureInfo.InvariantCulture,
                out double distance) ||
                !double.IsFinite(distance) || distance <= 0)
                throw new FormatException(
                    $"City line {lineNumber}: Invalid distance.");

            string direction = parts[3];

            bool twoWay = direction.Equals(
                "TwoWay", StringComparison.OrdinalIgnoreCase);

            bool oneWay = direction.Equals(
                "OneWay", StringComparison.OrdinalIgnoreCase);

            if (!twoWay && !oneWay)
                throw new FormatException(
                    $"City line {lineNumber}: Invalid direction.");

            var street = string.CompareOrdinal(from, to) < 0
                ? (from, to) : (to, from);

            if (!streets.Add(street))
                throw new FormatException(
                    $"City line {lineNumber}: Duplicate street.");

            graph.AddEdge(from, to, distance);

            if (twoWay)
                graph.AddEdge(to, from, distance);
            else
                oneWayCount++;
        }

        return (graph, streets.Count, oneWayCount);
    }
}
