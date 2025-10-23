using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Viktor.Data;
using Viktor.Data.Model;

namespace Viktor.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MachineController : Controller
{
    
    private readonly ApplicationDbContext _context;

    public MachineController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<Machine[]> GetMachines()
    {
        return await _context.Machines.ToArrayAsync();
    }
}