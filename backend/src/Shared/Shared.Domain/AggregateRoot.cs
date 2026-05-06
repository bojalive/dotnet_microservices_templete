namespace Shared.Domain;

public abstract class AggregateRoot : BaseEntity
{
    public int Version { get; protected set; }

    protected void IncrementVersion() => Version++;
}
