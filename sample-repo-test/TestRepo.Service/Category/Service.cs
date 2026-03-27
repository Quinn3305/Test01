using Microsoft.EntityFrameworkCore;
using TetPee.Repository;

namespace TetPee.Service.Category;

public class Service: IService
{
    private readonly AppDbContext _dbContext;
    public Service(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<string> CreateCategory(Request.CreateCategory request)
    {
        var existingCategoryQuery = _dbContext.Categories
            .Where(x => x.Name.ToLower().Trim() == request.Name.ToLower().Trim());
        var isExist = await existingCategoryQuery.AnyAsync();
        
        if(isExist) throw new Exception("Category already exists");

        var category = new Repository.Entity.Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            ParentId = request.ParentId,
        };
        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync();
        return "Add Category Successfully";
    }

    public async Task<List<Response.GetCategory>> GetCategory()
    {
        var query = _dbContext.Categories.Where(x => true);
        query = query.OrderBy(x=> x.Name);
        var selectedQuery = query.Select(x=> new Response.GetCategory()
        {
            Id = x.Id,
            Name = x.Name,
        });
        var result = await selectedQuery.ToListAsync();
        return result;
    }
    

    public async Task<List<Response.GetCategory>> GetCategoryById(Guid parentId)
    {
        var query = _dbContext.Categories.Where(x => x.Id == parentId);
        query = query.OrderBy(x=> x.Name);
        var selectedQuery = query.Select(x=> new Response.GetCategory()
        {
            Id = x.Id,
            Name = x.Name,
        });
        var result = await selectedQuery.ToListAsync();
        return result;
    }
}