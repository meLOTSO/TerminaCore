using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.TerminaApplicationCore.Contexts;
using TerminaCore.TerminaApplicationCore.Extensions;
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
        int rowStride = Texture.Width + 1;
        for (int r = 0; r < Texture.Height; r++)
        {
            Texture.Buffer.AsSpan(r * rowStride, Texture.Width).Fill(' ');
            Texture.Buffer[r * rowStride + Texture.Width] = '\n';
        }

        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int row = 0;
        int col = 0;

        foreach (string word in words)
        {
            if (col > 0 && col + word.Length > Texture.Width)
            {
                row++;
                col = 0;
            }
            if (row >= Texture.Height) break;

            int len = Math.Min(word.Length, Texture.Width - col);
            word.AsSpan(0, len).CopyTo(Texture.Buffer.AsSpan(row * rowStride + col, len));
            col += len + 1;
        }
    }

    public void Write(string text)
    {
        SetText(text);
        Show();
    }
}