using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VendingAPI.Data;
using VendingAPI.Models;

namespace VendingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _db;

    public SalesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: api/sales
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _db.Sales.ToListAsync();
        return Ok(sales);
    }

    // GET: api/sales/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale == null)
            return NotFound(new { message = "Продажа не найдена" });
        return Ok(sale);
    }

    // GET: api/sales/machine/{machineId} - продажи по аппарату
    [HttpGet("machine/{machineId}")]
    public async Task<IActionResult> GetByMachine(int machineId)
    {
        var sales = await _db.Sales
            .Where(s => s.MachineID == machineId)
            .ToListAsync();
        return Ok(sales);
    }

    // GET: api/sales/today - продажи за сегодня
    [HttpGet("today")]
    public async Task<IActionResult> GetToday()
    {
        var today = DateTime.Today;
        var sales = await _db.Sales
            .Where(s => s.SaleDateTime.Date == today)
            .ToListAsync();
        return Ok(sales);
    }

    // POST: api/sales
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Sale sale)
    {
        sale.SaleDateTime = DateTime.Now;
        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();
        return Ok(sale);
    }
}