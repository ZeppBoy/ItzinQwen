using Microsoft.AspNetCore.Mvc;
using ItzinQwen.Models;
using ItzinQwen.Data;
using Microsoft.EntityFrameworkCore;

namespace ItzinQwen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HexagramsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HexagramsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hexagram>>> GetHexagrams([FromQuery] string? lang = "en")
    {
        var hexagrams = await _context.Hexagrams
            .Include(h => h.Lines)
            .ToListAsync();

        return Ok(hexagrams);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Hexagram>> GetHexagram(int id, [FromQuery] string? lang = "en")
    {
        var hexagram = await _context.Hexagrams
            .Include(h => h.Lines)
            .FirstOrDefaultAsync(h => h.HexagramId == id);

        if (hexagram == null)
        {
            return NotFound();
        }

        return Ok(hexagram);
    }

    [HttpGet("{id}/lines")]
    public async Task<ActionResult<IEnumerable<HexagramLine>>> GetHexagramLines(int id, [FromQuery] string? lang = "en")
    {
        var lines = await _context.HexagramLines
            .Where(l => l.HexagramId == id)
            .OrderBy(l => l.LinePosition)
            .ToListAsync();

        return Ok(lines);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Hexagram>>> SearchHexagrams([FromQuery] string q, [FromQuery] string? lang = "en")
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return await GetHexagrams(lang);
        }

        var hexagrams = await _context.Hexagrams
            .Where(h => h.EnglishName.Contains(q) || 
                        h.ChineseName.Contains(q) || 
                        h.Pinyin.Contains(q) ||
                        h.Number.ToString().Contains(q))
            .Include(h => h.Lines)
            .ToListAsync();

        return Ok(hexagrams);
    }
}