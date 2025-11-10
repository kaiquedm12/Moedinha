// UserLoginDto.cs
namespace Backend.Dtos.Auth
{
    public class UserLoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
