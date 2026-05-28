using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pruebaApi.Data;
using pruebaApi.DTOs;
using pruebaApi.Models;

namespace pruebaApi.Controllers;

[ApiController]
[Route("api/animals")]
public class AnimalsController : ControllerBase
{
    private readonly VeterinaryDbContext _context;

    public AnimalsController(VeterinaryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AnimalResponseDto>>> GetAll()
    {
        var animals = await _context.Animals
            .AsNoTracking()
            .Include(animal => animal.Owner)
            .OrderBy(animal => animal.Name)
            .ToListAsync();

        return Ok(animals.Select(ToResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnimalResponseDto>> GetById(int id)
    {
        var animal = await _context.Animals
            .AsNoTracking()
            .Include(item => item.Owner)
            .FirstOrDefaultAsync(item => item.Id == id);

        return animal is null ? NotFound(new ApiErrorDto("Animal not found.")) : Ok(ToResponse(animal));
    }

    [HttpPost]
    public async Task<ActionResult<AnimalResponseDto>> Create(AnimalCreateDto dto)
    {
        if (dto.OwnerId.HasValue && !await _context.Owners.AnyAsync(owner => owner.Id == dto.OwnerId.Value))
        {
            return BadRequest(new ApiErrorDto("OwnerId does not exist."));
        }

        var animal = new Animal
        {
            Species = dto.Species.Trim(),
            Name = dto.Name.Trim(),
            Breed = dto.Breed.Trim(),
            Age = dto.Age,
            Sex = dto.Sex.Trim(),
            OwnerId = dto.OwnerId
        };

        _context.Animals.Add(animal);
        await _context.SaveChangesAsync();
        await _context.Entry(animal).Reference(item => item.Owner).LoadAsync();

        var response = ToResponse(animal);
        return CreatedAtAction(nameof(GetById), new { id = animal.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AnimalResponseDto>> Update(int id, AnimalUpdateDto dto)
    {
        var animal = await _context.Animals.Include(item => item.Owner).FirstOrDefaultAsync(item => item.Id == id);
        if (animal is null)
        {
            return NotFound(new ApiErrorDto("Animal not found."));
        }

        if (dto.OwnerId.HasValue && !await _context.Owners.AnyAsync(owner => owner.Id == dto.OwnerId.Value))
        {
            return BadRequest(new ApiErrorDto("OwnerId does not exist."));
        }

        animal.Species = dto.Species.Trim();
        animal.Name = dto.Name.Trim();
        animal.Breed = dto.Breed.Trim();
        animal.Age = dto.Age;
        animal.Sex = dto.Sex.Trim();
        animal.OwnerId = dto.OwnerId;

        await _context.SaveChangesAsync();
        await _context.Entry(animal).Reference(item => item.Owner).LoadAsync();

        return Ok(ToResponse(animal));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        if (animal is null)
        {
            return NotFound(new ApiErrorDto("Animal not found."));
        }

        _context.Animals.Remove(animal);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static AnimalResponseDto ToResponse(Animal animal) =>
        new(
            animal.Id,
            animal.Species,
            animal.Name,
            animal.Breed,
            animal.Age,
            animal.Sex,
            animal.Owner is null
                ? null
                : new OwnerResponseDto(animal.Owner.Id, animal.Owner.Dni, animal.Owner.FirstName, animal.Owner.LastName));
}
