namespace FluentApi.Graph;

public class GraphNode
{
    public readonly Dictionary<string, string> Attributes = new();

    public GraphNode(string name)
    {
        Name = name;
    }

    public string Name { get; }
}