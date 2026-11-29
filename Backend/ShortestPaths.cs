namespace Backend;

public class ShortestPaths
{
    private readonly Graph<string> _city;

    private readonly Dictionary<string,
        Dictionary<string, double>> _distances = new();

    private readonly Dictionary<string,
        Dictionary<string, string>> _previous = new();

    public ShortestPaths(Graph<string> city,
        IEnumerable<string> locations)
    {
        _city = city;

        var points = locations.Distinct().ToList();

        foreach (string point in points)
        {
            if (!_city.ContainsVertex(point))
                throw new ArgumentException(
                    $"Unknown location: {point}");
        }

        foreach (string point in points)
            Dijkstra(point);

        foreach (string from in points)
        {
            foreach (string to in points)
            {
                if (double.IsPositiveInfinity(Distance(from, to)))
                    throw new InvalidOperationException(
                        $"Location {to} is unreachable from {from}.");
            }
        }
    }

    private void Dijkstra(string source)
    {
        var distances = new Dictionary<string, double>();
        var previous = new Dictionary<string, string>();

        foreach (string vertex in _city.Vertices)
            distances[vertex] = double.PositiveInfinity;

        distances[source] = 0;

        var queue = new PriorityQueue<string, double>();

        queue.Enqueue(source, 0);

        while (queue.TryDequeue(out string? current,
            out double currentDistance))
        {
            if (currentDistance > distances[current])
                continue;

            foreach (var edge in _city.GetNeighbors(current))
            {
                double newDistance =
                    currentDistance + edge.Weight;

                if (newDistance < distances[edge.To])
                {
                    distances[edge.To] = newDistance;
                    previous[edge.To] = current;

                    queue.Enqueue(edge.To, newDistance);
                }
            }
        }

        _distances[source] = distances;
        _previous[source] = previous;
    }

    public double Distance(string from, string to)
    {
        return _distances[from][to];
    }

    public List<string> PathBetween(string from, string to)
    {
        var path = new List<string>();

        if (double.IsPositiveInfinity(Distance(from, to)))
            return path;

        string current = to;
        path.Add(current);

        while (current != from)
        {
            current = _previous[from][current];
            path.Add(current);
        }

        path.Reverse();

        return path;
    }
}
