using TetPee.Repository.Abstraction;

namespace TetPee.Repository.Entity;

public class Seller: BaseEntity<Guid>, IAudictable
{
    public required string TaxCode  { get; set; }
    public required string CompanyName { get; set; }
    public required string CompanyAddress { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; }
    
    public ICollection<Product> Categories { get; set; } =  new List<Product>();
    
    
}