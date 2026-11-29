using System.Globalization;

namespace FluentApi.Graph;

public static class DotGraphBuilder
{
    public static GraphBuilder DirectedGraph(string graphName)
    {
        var graph = new Graph(graphName, true, false);

        return new GraphBuilder(graph);
    }

    public static GraphBuilder UndirectedGraph(string graphName)
    {
        var graph = new Graph(graphName, false, false);

        return new GraphBuilder(graph);
    }
}

public class GraphBuilder(Graph graph)
{
    public string Build()
    {
        return graph.ToDotFormat();
    }

    public GraphElementBuilder<NodeConfig> AddNode(string nodeName)
    {
        var addedNode = graph.AddNode(nodeName);
        var config = new NodeConfig(addedNode);
        return new GraphElementBuilder<NodeConfig>(graph, config);
    }

    public GraphElementBuilder<EdgeConfig> AddEdge(string fromNodeName, string toNodeName)
    {
        var addedEdge = graph.AddEdge(fromNodeName, toNodeName);
        var config = new EdgeConfig(addedEdge);
        return new GraphElementBuilder<EdgeConfig>(graph, config);
    }
}

public class GraphElementBuilder<TConfig>(Graph graph, TConfig config) : GraphBuilder(graph)
{
    public GraphBuilder With(Action<TConfig> configureAttributes)
    {
        configureAttributes(config);

        return this;
    }
}

public abstract class AttributesConfig<TConfig>(Dictionary<string, string> attributes)
    where TConfig : AttributesConfig<TConfig>
{
    public TConfig Color(string color)
    {
        attributes["color"] = color;

        return (TConfig)this;
    }

    public TConfig Label(string label)
    {
        attributes["label"] = label;
        return (TConfig)this;
    }

    public TConfig FontSize(int fontSize)
    {
        attributes["fontsize"] = fontSize.ToString(CultureInfo.InvariantCulture);
        return (TConfig)this;
    }
}

public class NodeConfig(GraphNode node) : AttributesConfig<NodeConfig>(node.Attributes)
{
    public NodeConfig Shape(NodeShape shape)
    {
        node.Attributes["shape"] = shape.ToString().ToLowerInvariant();
        return this;
    }
}

public class EdgeConfig(GraphEdge edge) : AttributesConfig<EdgeConfig>(edge.Attributes)
{
    public EdgeConfig Weight(double weight)
    {
        edge.Attributes["weight"] = weight.ToString(CultureInfo.InvariantCulture);
        return this;
    }
}

public enum NodeShape
{
    Box,
    Ellipse
}