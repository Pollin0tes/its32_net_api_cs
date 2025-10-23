using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProiezioniController : ControllerBase
{
    private readonly CinemaContext _context;
    public ProiezioniController(CinemaContext context) => _context = context;

    [HttpGet]
    public async Task<IEnumerable<Proiezione>> GetAll() => await _context.Proiezioni.ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<Proiezione>> Get(Guid id)
    {
        var p = await _context.Proiezioni.FindAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]
    public async Task<ActionResult<Proiezione>> Create(Proiezione p)
    {
        p.Id = Guid.NewGuid();
        _context.Proiezioni.Add(p);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Proiezione p)
    {
        if (id != p.Id) return BadRequest();
        _context.Entry(p).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var p = await _context.Proiezioni.FindAsync(id);
        if (p == null) return NotFound();
        _context.Proiezioni.Remove(p);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
