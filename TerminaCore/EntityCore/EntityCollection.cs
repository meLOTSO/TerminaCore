using System;
using System.Collections.Generic;
using TerminaCore.EntityCore.Abstract;

namespace TerminaCore.EntityCore;

public class EntityCollection : IEntityCollection
{
    protected List<EntityBag> Entities = new();

    public void AddEntity<T>(T entity) where T : class
    {
        Type entityType = typeof(T);
        Entities.Add(new EntityBag(entityType, entity));
    }

    public void UseEntity<T>() where T : class
    {
        Type entityType = typeof(T);
        Entities.Add(new EntityBag(entityType, null));
    }

    public IEntityProvider BuildEntityProvider()
        => new EntityProvider(new List<EntityBag>(Entities));
}