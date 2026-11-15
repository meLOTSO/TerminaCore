using Game.Display.Abstract;
using TerminaCore.Graphics;

public class Select<T> : ISelect<T>
{
    private bool _selected = false;
    private bool _active = false;

    public Texture Texture { get; set; }
    public event Action<ISelect<T>>? OnSelect;
    public event Action<ISelect<T>>? OnSelectOut;
    public event Action<ISelect<T>>? OnActiveIn;
    public event Action<ISelect<T>>? OnActiveOut;

    public string Text { get; }
    public T Value { get; set; }
    public bool IsSelected => _selected;
    public bool IsActive => _active;

    public Select(string text, T value)
    {
        Text = text;
        Value = value;
        var texture = new Texture(text) { IgnoreSet = new() };
        this.Texture = texture;
        this.Texture.Tag = this;
        OnActiveIn += (select) => _active = true;
        OnActiveOut += (select) => _active = false;
    }

    public void SelectThis()
    {
        _selected = true;
        OnSelect?.Invoke(this);
    }

    public void SelectOut()
    {
        _selected = false;
        OnSelectOut?.Invoke(this);
    }

    public override string ToString()
    {
        return $"{Text}: {Value}";
    }
}