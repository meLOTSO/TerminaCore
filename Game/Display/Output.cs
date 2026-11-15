using TerminaCore.GameCore.Abstract.GameBasicFunctional;
using TerminaCore.GameCore.Contexts;
using TerminaCore.GameCore.Extensions;
using TerminaCore.Graphics;

namespace Game.Display;

public class Output : IDrawable
{
    private bool _show = false;

    public Texture Texture { get; }


    public Output(int width, int height, ConsoleColor? color = ConsoleColor.White, ConsoleColor? bgColor = ConsoleColor.Black)
    {
        Texture = new Texture(width, height, color, bgColor);
        Texture.IgnoreSet.Clear();
    }

    public void Draw(DrawContext context)
    {
        if (_show) context.Draw(Texture);
    }

    public void Show() => _show = true;
    public void Hide() => _show = false;

    public void SetText(string text)
    {
        Span<string> words = text.Split(' ').AsSpan();

        Array.Fill(Texture.Buffer, ' ');
        int lineLen = 0;
        int stride = 0;
        for (int i = 0; i < words.Length; i++)
        {
            if (lineLen + words[i].Length <= Texture.Width)
            {
                words[i].CopyTo(Texture.Buffer.AsSpan(lineLen + stride));
                lineLen += words[i].Length + 1;
            }
            else
            {
                stride = Texture.Width;
                lineLen = 0;
            }
        }
    }

    public void Write(string text)
    {
        SetText(text);
        Show();
    }
}