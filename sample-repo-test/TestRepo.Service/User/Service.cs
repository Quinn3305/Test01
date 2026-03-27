using Microsoft.EntityFrameworkCore;
using TetPee.Repository;

namespace TetPee.Service.User;

public class Service: IService
{
    private readonly AppDbContext _dbContext;
    public Service(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<string> CreateUser(Request.CreateUser request)
    {
        var existingUserQuery = _dbContext.Users.Where(x=> x.Email == request.Email);
        bool isExist = await existingUserQuery.AnyAsync();
        if (isExist) throw new Exception("User already exist");

        var user = new Repository.Entity.User
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password,
            
        };
        _dbContext.Add(user);
        var result = await _dbContext.SaveChangesAsync();
        if(result > 0) return "User add successfully";
        
        return "User add fail";
    }

    public async Task<Base.Response.PageResult<Response.GetUserResponse>> GetUsers(string? searchTerm, int pageSize, int pageIndex)
    {
        var query = _dbContext.Users.Where(x=> true);
        if (searchTerm != null)
        {
            query = query.Where(x => x.Email.Contains(searchTerm));
        }
        query = query.OrderBy(x => x.Email);
        query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);
        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            Email = x.Email,
            Password = x.Password,
            Role = x.role,
        });
        var list =  await selectedQuery.ToListAsync();
        var totalItems =  list.Count();
        var result = new Base.Response.PageResult<Response.GetUserResponse>()
        {
            TotalItems = totalItems,
            Items = list,
            PageSize = pageSize,
            PageIndex = pageIndex
        };
        return result;
    }

   
}