namespace Backend.Models
{
    public class Goal
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public string Name { get; set; } = null!;
        public decimal TargetValue { get; set; }
        public decimal CurrentValue { get; set; }
    }
}
