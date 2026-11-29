namespace Backend;

public class Graph<T> where T : notnull
{
    private readonly Dictionary<T, List<Edge<T>>> _adjacency = new();

    public bool Directed { get; }

    public Graph(bool directed = true)
    {
        Directed = directed;
    }

    public IEnumerable<T> Vertices => _adjacency.Keys;

    public int VertexCount => _adjacency.Count;

    public bool ContainsVertex(T vertex)
    {
        return _adjacency.ContainsKey(vertex);
    }

    public void AddVertex(T vertex)
    {
        if (!_adjacency.ContainsKey(vertex))
        {
            _adjacency[vertex] = new List<Edge<T>>();
        }
    }

    public void AddEdge(T from, T to, double weight)
    {
        AddVertex(from);
        AddVertex(to);

        _adjacency[from].Add(new Edge<T>(to, weight));

        if (!Directed)
        {
            _adjacency[to].Add(new Edge<T>(from, weight));
        }
    }

    public IReadOnlyList<Edge<T>> GetNeighbors(T vertex)
    {
        return _adjacency[vertex];
    }
}
