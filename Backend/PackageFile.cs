namespace Backend;

public static class PackageFile
{
    public static List<Package> Load(
        string path, Graph<string> city)
    {
        var pickups = new Dictionary<int, string>();
        var deliveries = new Dictionary<int, string>();
        var firstLines = new Dictionary<int, int>();

        int lineNumber = 0;

        foreach (string rawLine in File.ReadLines(path))
        {
            lineNumber++;
            string line = rawLine.Trim();

            if (line.Length == 0 || line.StartsWith("#"))
                continue;

            string[] parts = line.Split(',')
                .Select(p => p.Trim()).ToArray();

            if (parts.Length != 3)
                throw new FormatException(
                    $"Package line {lineNumber}: Invalid format.");

            string location = parts[0];
            string action = parts[1];

            if (!city.ContainsVertex(location))
                throw new FormatException(
                    $"Package line {lineNumber}: Unknown location.");

            if (!int.TryParse(parts[2], out int id) || id <= 0)
                throw new FormatException(
                    $"Package line {lineNumber}: Invalid package ID.");

            firstLines.TryAdd(id, lineNumber);

            if (action.Equals("Pickup",
                StringComparison.OrdinalIgnoreCase))
            {
                if (!pickups.TryAdd(id, location))
                    throw new FormatException(
                        $"Package line {lineNumber}: Duplicate pickup.");
            }
            else if (action.Equals("Delivery",
                StringComparison.OrdinalIgnoreCase))
            {
                if (!deliveries.TryAdd(id, location))
                    throw new FormatException(
                        $"Package line {lineNumber}: Duplicate delivery.");
            }
            else
            {
                throw new FormatException(
                    $"Package line {lineNumber}: Invalid action.");
            }
        }

        var packages = new List<Package>();

        foreach (int id in firstLines.Keys.OrderBy(x => x))
        {
            if (!pickups.ContainsKey(id) ||
                !deliveries.ContainsKey(id))
                throw new FormatException(
                    $"Package {id}, line {firstLines[id]}: Missing task.");

            packages.Add(new Package(
                id, pickups[id], deliveries[id]));
        }

        return packages;
    }
}
