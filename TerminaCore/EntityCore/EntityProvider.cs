using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using TerminaCore.EntityCore.Abstract;
using TerminaCore.Debug;
using System.Collections.Generic;
using System;
using System.ComponentModel.Design;
using System.Collections;
using System.Runtime.InteropServices.Marshalling;

namespace TerminaCore.EntityCore;

public class EntityProvider : IEntityProvider
{
    protected List<EntityBag> Entities = [];
    protected event Action<Entity<object>>? Contract;

    public EntityProvider() { }

    public EntityProvider(List<EntityBag> entities)
    {
        ArgumentNullException.ThrowIfNull(entities);
        Entities.AddRange(entities);
    }

    public Entity<T>? GetEntityOrDefault<T>() where T : class
    {
        var bag = Entities.FirstOrDefault(b => b.EntityType == typeof(T));
        if (bag is null || !bag.IsReleased()) return default;

        return new Entity<T>(bag);
    }

    public Entity<T> GetEntity<T>(bool tryRelease = true) where T : class
    {
        if (tryRelease) TryReleaseEntity<T>();

        var bag = Entities.FirstOrDefault(b => b.EntityType == typeof(T))
            ?? throw new InvalidOperationException($"Сущность '{typeof(T).Name}' не найдена.");

        if (!bag.IsReleased()) throw new InvalidOperationException($"Сущность '{typeof(T).Name}' не была реализована.");

        return new Entity<T>(bag);
    }

    public bool TryReleaseEntity<T>() where T : class
    {
        if (Entities.FirstOrDefault(b => b.EntityType == typeof(T)) is EntityBag bag && !bag.IsReleased())
        {
            T value = Activator.CreateInstance<T>();
            bag.EntityObject = value;
            return true;
        }
        return false;
    }

    public bool TryReleaseEntity<T>(T entity) where T : class
    {
        if (Entities.FirstOrDefault(b => b.EntityType == typeof(T)) is EntityBag bag && !bag.IsReleased())
        {
            bag.EntityObject = entity;
            return true;
        }
        return false;
    }

    public bool ReplaceEntity<T>(T entity) where T : class
    {
        if (Entities.FirstOrDefault(b => b.EntityType == typeof(T)) is EntityBag bag)
        {
            bag.EntityObject = entity;
            return true;
        }
        return false;
    }

    public bool ReplaceEntity(Type entityType, object entityObject)
    {
        if (!entityType.IsInstanceOfType(entityObject))
            throw new ArgumentException($"Объект типа '{entityObject.GetType().Name}' не совместим с целевым типом '{entityType.Name}'.");

        if (Entities.FirstOrDefault(b => b.EntityType == entityType) is EntityBag bag)
        {
            bag.EntityObject = entityObject;
            return true;
        }
        return false;
    }

    public bool IsReleasedEntity<T>() where T : class
    {
        if (Entities.FirstOrDefault(b => b.EntityType == typeof(T) && b.IsReleased()) is not null) return true;
        return false;
    }

    public bool TryReleaseEntity(Type entityType)
    {
        if (Entities.FirstOrDefault(b => b.EntityType == entityType) is EntityBag bag && !bag.IsReleased())
        {
            var ctor = entityType.GetConstructor(Type.EmptyTypes);
            if (ctor is null)
                throw new InvalidOperationException($"Тип '{entityType.Name}' не содержит публичного конструктора без параметров.");
            var entity = ctor?.Invoke(null);
            bag.EntityObject = entity;
            return true;
        }
        return false;
    }

    public bool TryReleaseEntity(Type entityType, object entityObject)
    {
        if (!entityType.IsInstanceOfType(entityObject))
            throw new ArgumentException($"Объект типа '{entityObject.GetType().Name}' не совместим с целевым типом '{entityType.Name}'.");

        if (Entities.FirstOrDefault(bag => bag.EntityType == entityType) is EntityBag bag && !bag.IsReleased())
        {
            bag.EntityObject = entityObject;
            return true;
        }
        return false;
    }
}