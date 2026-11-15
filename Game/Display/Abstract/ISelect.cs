using TerminaCore.Graphics;

namespace Game.Display.Abstract;

public interface ISelect<T>
{
    public Texture Texture { get; set; }
    public event Action<ISelect<T>>? OnSelect;
    public event Action<ISelect<T>>? OnSelectOut;
    public event Action<ISelect<T>>? OnActiveIn;
    public event Action<ISelect<T>>? OnActiveOut;

    public string Text { get; }
    public T Value { get; set; }
    public bool IsSelected { get; }
    public bool IsActive { get; }

    public void SelectThis();
    public void SelectOut();
}