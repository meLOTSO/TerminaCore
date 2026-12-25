using System.Text;
using TerminaCore.TerminaApplicationCore.Abstract.GameBasicFunctional;
using TerminaCore.Graphics;

namespace Game.Display.Abstract;

public interface IInput
{
    public Texture InputTexture { get; }
    public Texture LabelTexture { get; }
    public StringBuilder InputStringBuilder { get; }
    public string Label { get; }

    public void AddSymbol(char symbol);
    public char Backspace();
}