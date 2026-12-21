using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarService.Entities;
using CarService.Data;


namespace CarService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkOrderController(AppDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkOrder>>> GetAll()
        {
            return await _context.WorkOrders.ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Add(WorkOrder workOrder)
        {
            try
            {
                _context.WorkOrders.Add(workOrder);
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
            var workOrder = await _context.WorkOrders.FindAsync(id);
            if (workOrder == null)
                return NotFound();

            _context.WorkOrders.Remove(workOrder);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id, WorkOrder workOrder)
        {
            if (id != workOrder.Id)
                return BadRequest();

            var existed = await _context.WorkOrders.FindAsync(id);
            if (existed == null)
                return NotFound();

            _context.WorkOrders.Update(workOrder);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}