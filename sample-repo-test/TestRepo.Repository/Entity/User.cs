using TetPee.Repository.Abstraction;

namespace TetPee.Repository.Entity;

public class User: BaseEntity<Guid>, IAudictable
{
    public required string Name  { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string role { get; set; } = "User";
    
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    
    public Seller? Seller { get; set; }
}