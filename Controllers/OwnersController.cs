using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pruebaApi.Data;
using pruebaApi.DTOs;
using pruebaApi.Models;

namespace pruebaApi.Controllers;

[ApiController]
[Route("api/owners")]
public class OwnersController : ControllerBase
{
    private readonly VeterinaryDbContext _context;

    public OwnersController(VeterinaryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OwnerResponseDto>>> GetAll()
    {
        var owners = await _context.Owners
            .AsNoTracking()
            .OrderBy(owner => owner.LastName)
            .ThenBy(owner => owner.FirstName)
            .ToListAsync();

        return Ok(owners.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OwnerResponseDto>> GetById(int id)
    {
        var owner = await _context.Owners.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);

        return owner is null ? NotFound(new ApiErrorDto("Owner not found.")) : Ok(ToResponse(owner));
    }

    [HttpPost]
    public async Task<ActionResult<OwnerResponseDto>> Create(OwnerCreateDto dto)
    {
        if (await _context.Owners.AnyAsync(owner => owner.Dni == dto.Dni))
        {
            return Conflict(new ApiErrorDto("An owner with the same DNI already exists."));
        }

        var owner = new Owner
        {
            Dni = dto.Dni.Trim(),
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim()
        };

        _context.Owners.Add(owner);
        await _context.SaveChangesAsync();

        var response = ToResponse(owner);
        return CreatedAtAction(nameof(GetById), new { id = owner.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<OwnerResponseDto>> Update(int id, OwnerUpdateDto dto)
    {
        var owner = await _context.Owners.FindAsync(id);
        if (owner is null)
        {
            return NotFound(new ApiErrorDto("Owner not found."));
        }

        if (await _context.Owners.AnyAsync(item => item.Dni == dto.Dni && item.Id != id))
        {
            return Conflict(new ApiErrorDto("An owner with the same DNI already exists."));
        }

        owner.Dni = dto.Dni.Trim();
        owner.FirstName = dto.FirstName.Trim();
        owner.LastName = dto.LastName.Trim();

        await _context.SaveChangesAsync();

        return Ok(ToResponse(owner));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var owner = await _context.Owners.FindAsync(id);
        if (owner is null)
        {
            return NotFound(new ApiErrorDto("Owner not found."));
        }

        _context.Owners.Remove(owner);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static OwnerResponseDto ToResponse(Owner owner) =>
        new(owner.Id, owner.Dni, owner.FirstName, owner.LastName);
}
