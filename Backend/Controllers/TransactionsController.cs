using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TransactionsController(AppDbContext db)
        {
            _db = db;
        }

        private int GetUserId()
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.Parse(sub!);
        }

        [HttpGet] // lista do usuário
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var list = await _db.Transactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .Select(t => new TransactionDto {
                    Id = t.Id,
                    Amount = t.Amount,
                    Date = t.Date,
                    Note = t.Note,
                    Type = t.Type.ToString(),
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category != null ? t.Category.Name : null
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
        {
            var userId = GetUserId();

            var tx = new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Date = dto.Date ?? DateTime.UtcNow,
                Note = dto.Note,
                CategoryId = dto.CategoryId,
                Type = dto.Type?.ToLower() == "income" ? TransactionType.Income : TransactionType.Expense
            };

            _db.Transactions.Add(tx);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = tx.Id }, tx);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var tx = await _db.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (tx == null) return NotFound();

            _db.Transactions.Remove(tx);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // opcional: endpoints de edição, consulta por id, etc.
    }
}
