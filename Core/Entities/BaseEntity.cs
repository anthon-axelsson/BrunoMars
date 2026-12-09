namespace Core.Entities;

// Every entity inherits this, so GenericRepository<T> knows T has an Id.
public abstract class BaseEntity
{
    public int Id { get; set; }
}
