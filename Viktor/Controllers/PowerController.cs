using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Viktor.Data;
using Viktor.Data.Model;

namespace Viktor.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PowerController : Controller
{
    private readonly ApplicationDbContext _context;

    public PowerController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Consumes("application/json")]
    public async Task<IActionResult> PostPower(PowerDTO dto)
    {
        var token = dto.Token;
        if (token == null ||
            await _context.Tokens.FirstOrDefaultAsync(x => x.Token == dto.Token) == null)
        {
            return NotFound();
        }

        var model = new PowerModel()
        {
            MachineId = dto.MachineId,
            CurrentStorage = dto.CurrentStorage,
            Input = dto.Input,
            MaxStorage = dto.MaxStorage,
            Output = dto.Output,
            Time = DateTime.Now
        };

        await _context.PowerStats.AddAsync(model);

        await _context.SaveChangesAsync();
        
        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<PowerModel[]?> GetProject(int id)
    {
        return await _context.PowerStats.Where(x => x.MachineId == id).ToArrayAsync();
    }
    
    [HttpGet("{id}-{count}")]
    public async Task<PowerModel[]?> GetProject(int id, int count)
    {
        var arr = _context.PowerStats.Where(x => x.MachineId == id);
        return await arr.Skip(arr.Count() - count).ToArrayAsync();
    }
}