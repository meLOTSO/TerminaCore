using System;
using TerminaCore.DOMCore;
using TerminaCore.Graphics;

public class MapNode
{
    public ModelNode Map { get; } = null!;
    public bool[] MapBuffer { get; } = null!;

    public MapNode() { }

    public MapNode(ModelNode map)
    {
        ArgumentNullException.ThrowIfNull(map);
        Map = map;

        int width = map.Texture.Width;
        int height = map.Texture.Height;
        MapBuffer = new bool[width * height];

        foreach (var layer in map.Childs)
        {
            layer.ForEachBFS(node =>
            {
                int texW = node.Texture.Width;
                int texH = node.Texture.Height;

                for (int y = 0; y < texH; y++)
                {
                    for (int x = 0; x < texW; x++)
                    {
                        int worldX = node.Texture.X + x;
                        int worldY = node.Texture.Y + y;

                        if (worldX < 0 || worldX >= width || worldY < 0 || worldY >= height)
                            continue;

                        if (!node.Texture.IgnoreSet.Contains(node.Texture[y, x]))
                        {
                            MapBuffer[width * worldY + worldX] = true;
                        }
                    }
                }
            });
        }
    }

    public bool CollidesWith(Texture texture)
    {
        bool result = false;
        Map.ForEachBFS(node =>
        {
            if (result) return;
            if (texture.CollidesWith(node.Texture))
            {
                result = true;
            }
        });
        return result;
    }

    public bool IsWalkableCoord(int x, int y)
    {
        int width = Map.Texture.Width;
        int height = Map.Texture.Height;

        if (x < 0 || x >= width || y < 0 || y >= height)
            return false;

        return MapBuffer[y * width + x];
    }
}