// UserRegisterDto.cs
namespace Backend.Dtos.Auth
{
    public class UserRegisterDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Name { get; set; }
    }
}
