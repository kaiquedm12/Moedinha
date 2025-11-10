namespace Backend.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        // optionally: color, icon
        public string? Color { get; set; }
    }
}
