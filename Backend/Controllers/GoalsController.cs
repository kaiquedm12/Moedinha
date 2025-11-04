using Backend.Data;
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
    public class GoalsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public GoalsController(AppDbContext db) { _db = db; }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)!);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var goals = await _db.Goals.Where(g => g.UserId == userId).ToListAsync();
            return Ok(goals);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Goal dto)
        {
            var userId = GetUserId();
            dto.UserId = userId;
            _db.Goals.Add(dto);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
        }

        [HttpPost("{id}/increment")]
        public async Task<IActionResult> Increment(int id, [FromQuery] decimal value)
        {
            var userId = GetUserId();
            var goal = await _db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
            if (goal == null) return NotFound();
            goal.CurrentValue += value;
            await _db.SaveChangesAsync();
            return Ok(goal);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var goal = await _db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
            if (goal == null) return NotFound();
            _db.Goals.Remove(goal);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
