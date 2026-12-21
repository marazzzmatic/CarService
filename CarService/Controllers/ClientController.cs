using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarService.Entities;
using CarService.Data;

namespace CarService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Client>>> GetAll()
        {
            return await _context.Clients.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Client client)
        {
            try
            {
                _context.Clients.Add(client);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null)
                return NotFound();

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            if (id != client.Id)
                return BadRequest();

            var existed = await _context.Clients.FindAsync(id);
            if (existed == null)
                return NotFound();

            _context.Clients.Update(client);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}