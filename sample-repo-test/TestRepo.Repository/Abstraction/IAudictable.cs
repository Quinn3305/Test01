namespace TetPee.Repository.Abstraction;

public interface IAudictable
{
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}