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
}