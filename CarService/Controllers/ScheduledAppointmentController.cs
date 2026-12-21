using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarService.Entities;
using CarService.Data;

namespace CarService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduledAppointmentController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ScheduledAppointment>>> GetAll()
        {
            return await _context.ScheduledAppointments.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(ScheduledAppointment appointment)
        {
            try
            {
                _context.ScheduledAppointments.Add(appointment);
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
            var appointment = await _context.ScheduledAppointments.FindAsync(id);
            if (appointment == null)
                return NotFound();

            _context.ScheduledAppointments.Remove(appointment);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, ScheduledAppointment appointment)
        {
            if (id != appointment.Id)
                return BadRequest();

            var existed = await _context.ScheduledAppointments.FindAsync(id);
            if (existed == null)
                return NotFound();

            _context.ScheduledAppointments.Update(appointment);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}