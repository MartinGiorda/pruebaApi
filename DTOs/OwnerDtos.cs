using System.ComponentModel.DataAnnotations;

namespace pruebaApi.DTOs;

public record OwnerCreateDto(
    [Required, MaxLength(20)] string Dni,
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName);

public record OwnerUpdateDto(
    [Required, MaxLength(20)] string Dni,
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName);

public record OwnerResponseDto(
    int Id,
    string Dni,
    string FirstName,
    string LastName);
