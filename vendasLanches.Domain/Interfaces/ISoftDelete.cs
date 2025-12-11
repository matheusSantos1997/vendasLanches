namespace vendasLanches.Domain.Interfaces
{
    public interface ISoftDelete
    {
        bool IsDeleted { get; }
    }
}