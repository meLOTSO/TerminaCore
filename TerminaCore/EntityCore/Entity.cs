namespace TerminaCore.EntityCore;

public class Entity<T> where T : class
{
    private readonly EntityBag _bag;
    public T? Value => _bag.EntityObject as T;
    public event Action<T?>? OnValueChanged;

    public Entity(EntityBag bag)
    {
        _bag = bag;
        _bag.OnEntityChanged += HandleBagChanged;
    }

    private void HandleBagChanged(object? newObj)
    {
        OnValueChanged?.Invoke(newObj as T);
    }

    public bool IsReleased() => Value is not null;

    public static implicit operator T?(Entity<T> entity) => entity.Value;
}