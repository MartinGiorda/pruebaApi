using System.ComponentModel.DataAnnotations;

namespace pruebaApi.DTOs;

public record AnimalCreateDto(
    [Required, MaxLength(60)] string Species,
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(100)] string Breed,
    [Range(0, 100)] int Age,
    [Required, MaxLength(20)] string Sex,
    int? OwnerId);

public record AnimalUpdateDto(
    [Required, MaxLength(60)] string Species,
    [Required, MaxLength(100)] string Name,
    [Required, MaxLength(100)] string Breed,
    [Range(0, 100)] int Age,
    [Required, MaxLength(20)] string Sex,
    int? OwnerId);

public record AnimalResponseDto(
    int Id,
    string Species,
    string Name,
    string Breed,
    int Age,
    string Sex,
    OwnerResponseDto? Owner);
