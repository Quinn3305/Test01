namespace TetPee.Service.User;

public interface IService
{
    public Task<string> CreateUser(Request.CreateUser request);

    public Task<Base.Response.PageResult<Response.GetUserResponse>> GetUsers(
        string? searchTerm, int pageSize, int pageIndex);
}