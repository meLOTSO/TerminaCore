namespace TerminaCore.EntityCore;

public class EntityBag
{
    private object? _entityObject;

    public event Action<object?>? OnEntityChanged;
    public Type EntityType { get; set; }
    public object? EntityObject
    {
        get => _entityObject;
        set
        {
            if (ReferenceEquals(_entityObject, value)) return;
            _entityObject = value;
            OnEntityChanged?.Invoke(_entityObject);
        }
    }

    public EntityBag(Type entityType, object? entityObject)
    {
        EntityType = entityType;
        _entityObject = entityObject;
    }

    public bool IsReleased() => EntityObject is not null;
}