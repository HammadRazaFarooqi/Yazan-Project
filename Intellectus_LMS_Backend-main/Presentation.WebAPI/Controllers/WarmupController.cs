using Data.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Presentation.WebAPI.Controllers;

// Controller: WarmupController.cs
[ApiController]
[Route("api/[controller]")]
public class WarmupController : ControllerBase
{
    private readonly AppDbContext _db;

    public WarmupController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            // Simple query to force DB connection
            await _db.Database.ExecuteSqlRawAsync("SELECT 1");
            return Ok("Database is awake");
        }
        catch (Exception ex)
        {
            // Log the error if DB is still inaccessible
            return StatusCode(500, $"DB Wake-up failed: {ex.Message}");
        }
    }
}