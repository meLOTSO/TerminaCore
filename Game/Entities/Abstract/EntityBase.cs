using TerminaCore.Graphics;

namespace Game.Entities.Abstract;

public abstract class EntityBase
{
    private int _x = 0;
    private int _y = 0;
    private ConsoleColor? _color;
    private ConsoleColor? _bgColor;

    protected const int MAX_ARMOR = 20;

    public Guid Id { get; } = Guid.NewGuid();
    public abstract string Name { get; }
    public abstract Texture Texture { get; }
    public abstract int Health { get; protected set; }
    public abstract int Armor { get; }

    public int X { get => _x; set => SetX(value); }
    public int Y { get => _y; set => SetY(value); }
    public ConsoleColor? Color { get => _color; set => SetColor(value); }
    public ConsoleColor? BackgroundColor { get => _bgColor; set => SetBackgroundColor(value); }
    public event Action<EntityBase>? OnDamageGet;
    public event Action<EntityBase>? OnDie;
    public object? Tag { get; protected set; }

    public EntityBase()
    {
    }

    public void GetDamage(int damageValue)
    {
        Health -= damageValue;
        OnDamageGet?.Invoke(this);
        if (Health <= 0) OnDie?.Invoke(this);
    }

    public virtual void SetColor(ConsoleColor? color)
    {
        _color = color;
        Texture.ForegroundColor = color;
    }

    public virtual void SetBackgroundColor(ConsoleColor? color)
    {
        _bgColor = color;
        Texture.BackgroundColor = color;
    }

    public void SetColors(ConsoleColor? color, ConsoleColor? backgroundColor)
    {
        SetColor(color);
        SetBackgroundColor(backgroundColor);
    }

    public virtual void SetX(int x)
    {
        _x = x;
        Texture.X = x;
    }

    public virtual void SetY(int y)
    {
        _y = y;
        Texture.Y = y;
    }

    public virtual void SetXY(int x, int y)
    {
        SetX(x);
        SetY(y);
    }
}