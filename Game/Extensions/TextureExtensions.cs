using System.Diagnostics;
using TerminaCore.Graphics;

public static class TextureExtensions
{
    public static void WriteToBuffer(this Texture texture, string text)
    {
        string formatter = (text.Length > texture.Width ? text[..texture.Width] : text).PadRight(texture.Width);
        formatter.AsSpan().CopyTo(texture.Buffer);
    }

    public static void WriteToBufferEnd(this Texture texture, string text)
    {
        string formatter = (text.Length > texture.Width ? text[..texture.Width] : text).PadLeft(texture.Width);
        formatter.AsSpan().CopyTo(texture.Buffer);
    }
}