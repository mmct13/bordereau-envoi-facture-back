using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NumeroBordereaux.Domain.Entities;
using NumeroBordereaux.Persistence.Data;

namespace NumeroBordereaux.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BordereauxController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BordereauxController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bordereau>>> GetBordereaux()
    {
        return await _context.Bordereaux.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bordereau>> GetBordereau(int id)
    {
        var bordereau = await _context.Bordereaux.FindAsync(id);

        if (bordereau == null)
        {
            return NotFound();
        }

        return bordereau;
    }

    [HttpPost]
    public async Task<ActionResult<Bordereau>> PostBordereau(Bordereau bordereau)
    {
        _context.Bordereaux.Add(bordereau);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBordereau), new { id = bordereau.Id }, bordereau);
    }
}
