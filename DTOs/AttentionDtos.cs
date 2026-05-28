using System.ComponentModel.DataAnnotations;

namespace pruebaApi.DTOs;

public record AttentionCreateDto(
    [Required, MaxLength(500)] string ConsultationReason,
    [Required, MaxLength(1000)] string Treatment,
    [MaxLength(1000)] string? Medications,
    DateOnly AttentionDate);

public record AttentionUpdateDto(
    [Required, MaxLength(500)] string ConsultationReason,
    [Required, MaxLength(1000)] string Treatment,
    [MaxLength(1000)] string? Medications,
    DateOnly AttentionDate);

public record AttentionResponseDto(
    int Id,
    int AnimalId,
    string ConsultationReason,
    string Treatment,
    string? Medications,
    DateOnly AttentionDate,
    DateTime RegisteredAt);
