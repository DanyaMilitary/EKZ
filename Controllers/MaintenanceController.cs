using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaintenanceController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaintenanceController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/maintenance - все записи обслуживания
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var records = await _db.Maintenances.ToListAsync();
        return Ok(records);
    }

    // GET: api/maintenance/{id} - одна запись
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var record = await _db.Maintenances.FindAsync(id);
        if (record == null)
            return NotFound(new { message = "Запись не найдена" });
        return Ok(record);
    }

    // GET: api/maintenance/machine/{machineId} - обслуживание конкретного аппарата
    [HttpGet("machine/{machineId}")]
    public async Task<IActionResult> GetByMachine(int machineId)
    {
        var records = await _db.Maintenances
            .Where(m => m.MachineID == machineId)
            .ToListAsync();
        return Ok(records);
    }

    // POST: api/maintenance - добавить запись об обслуживании
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Maintenance record)
    {
        _db.Maintenances.Add(record);
        await _db.SaveChangesAsync();
        return Ok(record);
    }

    // DELETE: api/maintenance/{id} - удалить запись
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _db.Maintenances.FindAsync(id);
        if (record == null)
            return NotFound(new { message = "Запись не найдена" });

        _db.Maintenances.Remove(record);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Запись удалена" });
    }
}