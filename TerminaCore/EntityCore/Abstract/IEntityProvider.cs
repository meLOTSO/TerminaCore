using TerminaCore.EntityCore;

namespace TerminaCore.EntityCore.Abstract;

public interface IEntityProvider
{
    public Entity<T>? GetEntityOrDefault<T>() where T : class;
    public Entity<T> GetEntity<T>(bool tryRelease = false) where T : class;
    public bool TryReleaseEntity<T>() where T : class;
    public bool TryReleaseEntity<T>(T entity) where T : class;
    public bool ReplaceEntity<T>(T entity) where T : class;
    public bool IsReleasedEntity<T>() where T : class;

    public bool TryReleaseEntity(Type entityType);
    public bool TryReleaseEntity(Type entityType, object entityObject);
    public bool ReplaceEntity(Type entityType, object entityObject);
}