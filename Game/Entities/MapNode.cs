using TerminaCore.DOMCore;

public class MapNode
{
    public ModelNode Map { get; } = null!;

    public MapNode()
    {
    }
    public MapNode(ModelNode map)
    {
        Map = map;
    }
}