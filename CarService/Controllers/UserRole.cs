using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarService.Entities;
using CarService.Data;


namespace CarService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserRole>>> GetAll()
        {
            return await _context.UserRoles.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserRole userRole)
        {
            try
            {
                _context.UserRoles.Add(userRole);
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
            var userRole = await _context.UserRoles.FindAsync(id);
            if (userRole == null)
                return NotFound();

            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, UserRole userRole)
        {
            if (id != userRole.Id)
                return BadRequest();

            var existed = await _context.UserRoles.FindAsync(id);
            if (existed == null)
                return NotFound();

            _context.UserRoles.Update(userRole);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}