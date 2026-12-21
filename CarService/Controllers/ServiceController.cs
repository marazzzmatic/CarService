using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarService.Entities;
using CarService.Data;


namespace CarService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Service>>> GetAll()
        {
            return await _context.Services.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Service service)
        {
            try
            {
                _context.Services.Add(service);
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
            var service = await _context.Services.FindAsync(id);
            if (service == null)
                return NotFound();

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, Service service)
        {
            if (id != service.Id)
                return BadRequest();

            var existed = await _context.Services.FindAsync(id);
            if (existed == null)
                return NotFound();

            _context.Services.Update(service);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}