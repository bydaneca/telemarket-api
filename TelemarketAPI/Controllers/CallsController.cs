using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemarketAPI.Data;
using TelemarketAPI.Models;

namespace TelemarketAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CallsController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetCalls()
        {
            var calls = await _context.Calls
                .Include(c => c.Restaurant)
                .ToListAsync();
            return Ok(calls);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCall([FromBody] CallRecord call)
        {
            _context.Calls.Add(call);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCalls), new { id = call.Id }, call);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCallById(int id)
        {
            var call = await _context.Calls
                .Include(c => c.Restaurant)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (call == null)
            {
                return NotFound();
            }
            return Ok(call);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCall(int id, [FromBody] CallRecord call)
        {
            var existing = await _context.Calls.FindAsync(id);
            if (existing == null) return NotFound();

            existing.RestaurantId = call.RestaurantId;
            existing.ContactName = call.ContactName;
            existing.ContactNumber = call.ContactNumber;
            existing.Outcome = call.Outcome;
            existing.Notes = call.Notes;
            existing.Actions = call.Actions;
            existing.ActionDate = call.ActionDate;
            existing.CallDate = call.CallDate;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCall(int id)
        {
            var call = await _context.Calls.FindAsync(id);
            if (call == null)
            {
                return NotFound();
            }
            _context.Calls.Remove(call);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
