using Microsoft.EntityFrameworkCore;
using TetPee.Repository;

namespace TetPee.Service.Seller;

public class Service : IService
{
    private readonly AppDbContext _dbContext;
    
    public Service(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<string> CreateSeller(Request.CreateSeller request)
    {
        var existingUserQuery = _dbContext.Users.Where(x=> x.Email == request.Email);
        bool isExist = await existingUserQuery.AnyAsync();
        if (isExist) throw new Exception("User already exist");

        var user = new Repository.Entity.User
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password,
            role = "Seller"
            
        };
        _dbContext.Add(user);
        var result = await _dbContext.SaveChangesAsync();
        if(result > 0)
        {
            var seller = new Repository.Entity.Seller()
            {
                CompanyAddress = request.company_address,
                CompanyName = request.company_name,
                TaxCode = request.tax_code,
                UserId = user.Id,
            };
            _dbContext.Add(seller);
            var sellerResult = await _dbContext.SaveChangesAsync();
            if (sellerResult > 0)
            {
                return "sucsess"; 
            }
             
        }
        
        return "Add Seller fail";
    }
}