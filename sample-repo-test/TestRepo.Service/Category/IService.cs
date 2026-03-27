namespace TetPee.Service.Category;

public interface IService
{
    public Task<string> CreateCategory(Request.CreateCategory request);
    
    public Task<List<Response.GetCategory>> GetCategory();
    public Task<List<Response.GetCategory>> GetCategoryById(Guid parentId);
}