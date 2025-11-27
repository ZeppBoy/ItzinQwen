using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ItzinQwen.Models;
using ItzinQwen.Data;
using Microsoft.EntityFrameworkCore;
using ItzinQwen.DTOs;

namespace ItzinQwen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsultationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ConsultationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("toss")]
    [Authorize]
    public async Task<ActionResult<object>> PerformToss()
    {
        // Simulate a single coin toss result
        // In the actual consultation, we'll have 6 tosses, each with 3 coins
        var coin1 = Random.Shared.Next(0, 2); // 0 or 1
        var coin2 = Random.Shared.Next(0, 2);
        var coin3 = Random.Shared.Next(0, 2);
        
        var result = new
        {
            coin1 = coin1 == 1 ? "heads" : "tails",
            coin2 = coin2 == 1 ? "heads" : "tails",
            coin3 = coin3 == 1 ? "heads" : "tails",
            timestamp = DateTime.UtcNow
        };

        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Consultation>> CreateConsultation(CreateConsultationDto model)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);
        
        var consultation = new Consultation
        {
            ConsultationId = Guid.NewGuid(),
            UserId = userId,
            Question = model.Question,
            ConsultationDate = DateTime.UtcNow,
            PrimaryHexagramId = model.PrimaryHexagramId,
            RelatingHexagramId = model.RelatingHexagramId,
            ChangingLines = model.ChangingLines,
            CoinTossResults = model.CoinTossResults,
            UserNotes = model.UserNotes
        };

        _context.Consultations.Add(consultation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetConsultation), new { id = consultation.ConsultationId }, consultation);
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Consultation>>> GetConsultations([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var consultations = await _context.Consultations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ConsultationDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(c => c.PrimaryHexagram)
            .ToListAsync();

        return Ok(consultations);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<Consultation>> GetConsultation(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var consultation = await _context.Consultations
            .Include(c => c.PrimaryHexagram)
            .Include(c => c.RelatingHexagram)
            .FirstOrDefaultAsync(c => c.ConsultationId == id && c.UserId == userId);

        if (consultation == null)
        {
            return NotFound();
        }

        return Ok(consultation);
    }

    [HttpPut("{id}/notes")]
    [Authorize]
    public async Task<IActionResult> UpdateNotes(Guid id, UpdateNotesDto model)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var consultation = await _context.Consultations
            .FirstOrDefaultAsync(c => c.ConsultationId == id && c.UserId == userId);

        if (consultation == null)
        {
            return NotFound();
        }

        consultation.UserNotes = model.Notes;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteConsultation(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var consultation = await _context.Consultations
            .FirstOrDefaultAsync(c => c.ConsultationId == id && c.UserId == userId);

        if (consultation == null)
        {
            return NotFound();
        }

        _context.Consultations.Remove(consultation);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("stats")]
    [Authorize]
    public async Task<ActionResult<object>> GetUserStats()
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var totalConsultations = await _context.Consultations
            .Where(c => c.UserId == userId)
            .CountAsync();

        var recentConsultations = await _context.Consultations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ConsultationDate)
            .Take(5)
            .Select(c => new { c.ConsultationDate, c.Question, c.PrimaryHexagramId })
            .ToListAsync();

        var stats = new
        {
            TotalConsultations = totalConsultations,
            RecentConsultations = recentConsultations
        };

        return Ok(stats);
    }

    [HttpGet("export")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<Consultation>>> ExportConsultations()
    {
        var userId = Guid.Parse(User.FindFirst("nameid")?.Value ?? string.Empty);

        var consultations = await _context.Consultations
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.ConsultationDate)
            .Include(c => c.PrimaryHexagram)
            .ToListAsync();

        return Ok(consultations);
    }
}