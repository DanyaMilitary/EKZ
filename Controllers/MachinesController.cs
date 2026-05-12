using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MachinesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MachinesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/machines
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var machines = await _db.VendingMachines.ToListAsync();
        return Ok(machines);
    }

    // GET: api/machines/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var machine = await _db.VendingMachines.FindAsync(id);
        if (machine == null)
            return NotFound();
        return Ok(machine);
    }

    // POST: api/machines
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VendingMachine machine)
    {
        // Проверяем, есть ли уже аппарат с таким серийным номером
        var exists = await _db.VendingMachines
            .AnyAsync(m => m.SerialNumber == machine.SerialNumber);

        if (exists)
        {
            return BadRequest(new { error = "ТА с таким серийным номером уже существует" });
        }

        // Убираем ID (пусть MySQL сам назначит)
        machine.MachineID = 0;

        _db.VendingMachines.Add(machine);
        await _db.SaveChangesAsync();
        return Ok(machine);
    }
}