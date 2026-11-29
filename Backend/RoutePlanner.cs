namespace Backend;

public class RoutePlanner
{
    private readonly IReadOnlyList<Package> _packages;
    private readonly string _start;
    private readonly ShortestPaths _paths;
    private readonly List<Stop> _stops = new();
    private readonly double[,] _distance;
    private readonly int _origin;

    private const int Restarts = 1000;
    private const int Seed = 2026;

    public double GreedyDistance { get; private set; }

    public RoutePlanner(
        Graph<string> city,
        IReadOnlyList<Package> packages,
        string start)
    {
        _packages = packages;
        _start = start;

        foreach (var package in packages)
        {
            _stops.Add(new Stop(package.Pickup,
                StopKind.Pickup, package.Id));

            _stops.Add(new Stop(package.Delivery,
                StopKind.Delivery, package.Id));
        }

        var locations = _stops.Select(s => s.Location)
            .Append(start);

        _paths = new ShortestPaths(city, locations);

        _origin = _stops.Count;
        _distance = new double[_origin + 1, _origin + 1];

        for (int i = 0; i <= _origin; i++)
        {
            for (int j = 0; j <= _origin; j++)
            {
                string from = i == _origin
                    ? start : _stops[i].Location;

                string to = j == _origin
                    ? start : _stops[j].Location;

                _distance[i, j] = _paths.Distance(from, to);
            }
        }
    }

    // Calculate the total distance of a route.
    private double Cost(List<int> route)
    {
        double total = 0;
        int previous = _origin;

        foreach (int stop in route)
        {
            total += _distance[previous, stop];
            previous = stop;
        }

        return total;
    }

    // Build the initial nearest-neighbor route.
    private List<int> Greedy()
    {
        var route = new List<int>();
        var visited = new bool[_stops.Count];

        int current = _origin;

        while (route.Count < _stops.Count)
        {
            int best = -1;
            double minimum = double.PositiveInfinity;

            for (int i = 0; i < _stops.Count; i++)
            {
                if (visited[i])
                    continue;

                if (i % 2 == 1 && !visited[i - 1])
                    continue;

                if (_distance[current, i] < minimum)
                {
                    minimum = _distance[current, i];
                    best = i;
                }
            }

            route.Add(best);
            visited[best] = true;
            current = best;
        }

        return route;
    }

    // Calculate the extra cost of inserting one stop.
    private double ExtraCost(
        List<int> route, int stop, int position)
    {
        int previous = position == 0
            ? _origin : route[position - 1];

        double extra = _distance[previous, stop];

        if (position < route.Count)
        {
            int next = route[position];

            extra += _distance[stop, next]
                - _distance[previous, next];
        }

        return extra;
    }

    // Insert a pickup and delivery in their best positions.
    private void InsertPair(List<int> route, int package)
    {
        int pickup = package * 2;
        int delivery = pickup + 1;

        int bestPickup = 0;
        int bestDelivery = 0;

        double bestCost = double.PositiveInfinity;

        for (int i = 0; i <= route.Count; i++)
        {
            double pickupCost = ExtraCost(route, pickup, i);

            for (int j = i; j <= route.Count; j++)
            {
                double extra;

                if (i == j)
                {
                    int previous = i == 0
                        ? _origin : route[i - 1];

                    extra = _distance[previous, pickup]
                        + _distance[pickup, delivery];

                    if (i < route.Count)
                    {
                        int next = route[i];

                        extra += _distance[delivery, next]
                            - _distance[previous, next];
                    }
                }
                else
                {
                    extra = pickupCost
                        + ExtraCost(route, delivery, j);
                }

                if (extra < bestCost)
                {
                    bestCost = extra;
                    bestPickup = i;
                    bestDelivery = j;
                }
            }
        }

        route.Insert(bestPickup, pickup);
        route.Insert(bestDelivery + 1, delivery);
    }

    // Shuffle the package order.
    private void Shuffle(int[] order, Random random)
    {
        for (int i = order.Length - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);

            (order[i], order[j]) =
                (order[j], order[i]);
        }
    }

    // Improve the route by relocating packages and stops.
    private List<int> Improve(
        List<int> route, Random random)
    {
        int[] order = Enumerable.Range(
            0, _packages.Count).ToArray();

        for (int pass = 0; pass < 12; pass++)
        {
            bool improved = false;

            Shuffle(order, random);

            foreach (int package in order)
            {
                var candidate = new List<int>(route);

                candidate.Remove(package * 2);
                candidate.Remove(package * 2 + 1);

                InsertPair(candidate, package);

                if (Cost(candidate) < Cost(route))
                {
                    route = candidate;
                    improved = true;
                }
            }

            for (int stop = 0; stop < _stops.Count; stop++)
            {
                var candidate = new List<int>(route);

                candidate.Remove(stop);

                int partner = candidate.IndexOf(stop ^ 1);

                int first = stop % 2 == 0
                    ? 0 : partner + 1;

                int last = stop % 2 == 0
                    ? partner : candidate.Count;

                int bestPosition = first;
                double bestCost = double.PositiveInfinity;

                for (int i = first; i <= last; i++)
                {
                    double extra = ExtraCost(
                        candidate, stop, i);

                    if (extra < bestCost)
                    {
                        bestCost = extra;
                        bestPosition = i;
                    }
                }

                candidate.Insert(bestPosition, stop);

                if (Cost(candidate) < Cost(route))
                {
                    route = candidate;
                    improved = true;
                }
            }

            if (!improved)
                break;
        }

        return route;
    }

    // Search for the best route using multiple restarts.
    public List<Stop> Plan()
    {
        var random = new Random(Seed);

        var greedy = Greedy();
        GreedyDistance = Cost(greedy);

        var best = Improve(greedy, random);

        int[] order = Enumerable.Range(
            0, _packages.Count).ToArray();

        for (int attempt = 0; attempt < Restarts; attempt++)
        {
            Shuffle(order, random);

            List<int> candidate;

            if (attempt % 3 == 0)
            {
                candidate = new List<int>();

                foreach (int package in order)
                    InsertPair(candidate, package);
            }
            else
            {
                candidate = new List<int>(best);

                int count = Math.Min(
                    order.Length, random.Next(3, 11));

                for (int i = 0; i < count; i++)
                {
                    candidate.Remove(order[i] * 2);
                    candidate.Remove(order[i] * 2 + 1);
                }

                for (int i = 0; i < count; i++)
                    InsertPair(candidate, order[i]);
            }

            candidate = Improve(candidate, random);

            if (Cost(candidate) < Cost(best))
                best = candidate;
        }

        var result = best.Select(i => _stops[i]).ToList();

        result = GroupTasks(result);

        if (!IsValid(result))
            throw new InvalidOperationException(
                "The generated route is invalid.");

        return result;
    }

    // Complete available tasks at the same location.
    private List<Stop> GroupTasks(List<Stop> route)
    {
        var result = new List<Stop>();
        var picked = new HashSet<int>();
        var delivered = new HashSet<int>();

        var locations = route.Select(s => s.Location)
            .Prepend(_start);

        foreach (string location in locations)
        {
            foreach (var p in _packages)
            {
                if (p.Delivery == location &&
                    picked.Contains(p.Id) &&
                    delivered.Add(p.Id))
                {
                    result.Add(new Stop(location,
                        StopKind.Delivery, p.Id));
                }
            }

            foreach (var p in _packages)
            {
                if (p.Pickup == location && picked.Add(p.Id))
                {
                    result.Add(new Stop(location,
                        StopKind.Pickup, p.Id));
                }
            }

            foreach (var p in _packages)
            {
                if (p.Delivery == location &&
                    picked.Contains(p.Id) &&
                    delivered.Add(p.Id))
                {
                    result.Add(new Stop(location,
                        StopKind.Delivery, p.Id));
                }
            }
        }

        return result;
    }

    // Recalculate the total distance in meters.
    public double TotalDistance(List<Stop> route)
    {
        double total = 0;
        string previous = _start;

        foreach (var stop in route)
        {
            total += _paths.Distance(
                previous, stop.Location);

            previous = stop.Location;
        }

        return total;
    }

    // Verify pickups, deliveries and their precedence.
    public bool IsValid(List<Stop> route)
    {
        var picked = new HashSet<int>();
        var delivered = new HashSet<int>();

        var packages = _packages.ToDictionary(p => p.Id);

        if (route.Count != _packages.Count * 2)
            return false;

        foreach (var stop in route)
        {
            if (!packages.TryGetValue(
                stop.PackageId, out var package))
                return false;

            if (stop.Kind == StopKind.Pickup)
            {
                if (stop.Location != package.Pickup ||
                    !picked.Add(stop.PackageId))
                    return false;
            }
            else if (stop.Kind == StopKind.Delivery)
            {
                if (stop.Location != package.Delivery ||
                    !picked.Contains(stop.PackageId) ||
                    !delivered.Add(stop.PackageId))
                    return false;
            }
            else
                return false;
        }

        return picked.Count == _packages.Count &&
            delivered.Count == _packages.Count;
    }

    public List<string> PathBetween(string from, string to)
    {
        return _paths.PathBetween(from, to);
    }
}
