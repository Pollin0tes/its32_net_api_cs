[ApiController]
[Route("api/[controller]")]
public class BigliettiController : ControllerBase
{
    private readonly CinemaContext _context;
    public BigliettiController(CinemaContext context) => _context = context;

    [HttpGet]
    public async Task<IEnumerable<Biglietto>> GetAll() =>
        await _context.Biglietti.Include(b => b.Proiezione).ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Biglietto>> Create(Biglietto b)
    {
        b.Id = Guid.NewGuid();
        b.OrarioAcquisto = DateTime.UtcNow;
        _context.Biglietti.Add(b);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = b.Id }, b);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var b = await _context.Biglietti.FindAsync(id);
        if (b == null) return NotFound();
        _context.Biglietti.Remove(b);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
