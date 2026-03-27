namespace TetPee.Service.Category;

public class Request
{
    public class CreateCategory
    {
        public required string Name { get; set; }
        public Guid? ParentId { get; set; } = null!;
    }
}