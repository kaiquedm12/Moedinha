using Backend.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ReportsController(AppDbContext db) { _db = db; }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);

        [HttpGet("totals")]
        public async Task<IActionResult> Totals()
        {
            var userId = GetUserId();
            var totalIncome = await _db.Transactions.Where(t => t.UserId == userId && t.Type == Models.TransactionType.Income).SumAsync(t => (decimal?)t.Amount) ?? 0m;
            var totalExpense = await _db.Transactions.Where(t => t.UserId == userId && t.Type == Models.TransactionType.Expense).SumAsync(t => (decimal?)t.Amount) ?? 0m;
            var balance = totalIncome - totalExpense;

            return Ok(new { totalIncome, totalExpense, balance });
        }

        [HttpGet("by-category")]
        public async Task<IActionResult> ByCategory()
        {
            var userId = GetUserId();
            var query = await _db.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .GroupBy(t => new { t.CategoryId, CategoryName = t.Category != null ? t.Category.Name : "Sem categoria", t.Type })
                .Select(g => new {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    Type = g.Key.Type.ToString(),
                    Total = g.Sum(x => x.Amount)
                })
                .ToListAsync();

            return Ok(query);
        }
    }
}
