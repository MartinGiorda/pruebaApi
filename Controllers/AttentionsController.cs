using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pruebaApi.Data;
using pruebaApi.DTOs;
using pruebaApi.Models;

namespace pruebaApi.Controllers;

[ApiController]
[Route("api/animals/{animalId:int}/attentions")]
public class AttentionsController : ControllerBase
{
    private readonly VeterinaryDbContext _context;

    public AttentionsController(VeterinaryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttentionResponseDto>>> GetAllByAnimal(int animalId)
    {
        if (!await _context.Animals.AnyAsync(animal => animal.Id == animalId))
        {
            return NotFound(new ApiErrorDto("Animal not found."));
        }

        var attentions = await _context.Attentions
            .AsNoTracking()
            .Where(attention => attention.AnimalId == animalId)
            .OrderByDescending(attention => attention.AttentionDate)
            .ToListAsync();

        return Ok(attentions.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttentionResponseDto>> GetById(int animalId, int id)
    {
        var attention = await _context.Attentions
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.AnimalId == animalId && item.Id == id);

        return attention is null ? NotFound(new ApiErrorDto("Attention not found.")) : Ok(ToResponse(attention));
    }

    [HttpPost]
    public async Task<ActionResult<AttentionResponseDto>> Create(int animalId, AttentionCreateDto dto)
    {
        if (!await _context.Animals.AnyAsync(animal => animal.Id == animalId))
        {
            return NotFound(new ApiErrorDto("Animal not found."));
        }

        var validationError = ValidateAttentionDate(dto.AttentionDate);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        var attention = new Attention
        {
            AnimalId = animalId,
            ConsultationReason = dto.ConsultationReason.Trim(),
            Treatment = dto.Treatment.Trim(),
            Medications = string.IsNullOrWhiteSpace(dto.Medications) ? null : dto.Medications.Trim(),
            AttentionDate = dto.AttentionDate,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Attentions.Add(attention);
        await _context.SaveChangesAsync();

        var response = ToResponse(attention);
        return CreatedAtAction(nameof(GetById), new { animalId, id = attention.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AttentionResponseDto>> Update(int animalId, int id, AttentionUpdateDto dto)
    {
        var attention = await _context.Attentions.FirstOrDefaultAsync(item => item.AnimalId == animalId && item.Id == id);
        if (attention is null)
        {
            return NotFound(new ApiErrorDto("Attention not found."));
        }

        var validationError = ValidateAttentionDate(dto.AttentionDate);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        attention.ConsultationReason = dto.ConsultationReason.Trim();
        attention.Treatment = dto.Treatment.Trim();
        attention.Medications = string.IsNullOrWhiteSpace(dto.Medications) ? null : dto.Medications.Trim();
        attention.AttentionDate = dto.AttentionDate;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(attention));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int animalId, int id)
    {
        var attention = await _context.Attentions.FirstOrDefaultAsync(item => item.AnimalId == animalId && item.Id == id);
        if (attention is null)
        {
            return NotFound(new ApiErrorDto("Attention not found."));
        }

        _context.Attentions.Remove(attention);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ApiErrorDto? ValidateAttentionDate(DateOnly attentionDate)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var minimumAllowedDate = today.AddDays(-30);

        if (attentionDate > today)
        {
            return new ApiErrorDto("AttentionDate cannot be after today.");
        }

        if (attentionDate < minimumAllowedDate)
        {
            return new ApiErrorDto("AttentionDate cannot be more than 30 days before today.");
        }

        return null;
    }

    private static AttentionResponseDto ToResponse(Attention attention) =>
        new(
            attention.Id,
            attention.AnimalId,
            attention.ConsultationReason,
            attention.Treatment,
            attention.Medications,
            attention.AttentionDate,
            attention.RegisteredAt);
}
