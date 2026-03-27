namespace TetPee.Service.User;

public class Request
{
    public class CreateUser
    {
        public string Name { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}