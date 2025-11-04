using System;

namespace Backend.Dtos
{
    public class CreateTransactionDto
    {
        public decimal Amount { get; set; }
        public string Type { get; set; } = "Expense"; // "Income" or "Expense"
        public DateTime? Date { get; set; }
        public string? Note { get; set; }
        public int? CategoryId { get; set; }
    }

    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = null!;
        public DateTime Date { get; set; }
        public string? Note { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
