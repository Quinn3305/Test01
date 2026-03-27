namespace TetPee.Service.User;

public class Response
{
    public class GetUserResponse
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}