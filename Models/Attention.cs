using System.ComponentModel.DataAnnotations;

namespace pruebaApi.Models;

public class Attention
{
    public int Id { get; set; }

    public int AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;

    [Required]
    [MaxLength(500)]
    public string ConsultationReason { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Treatment { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Medications { get; set; }

    public DateOnly AttentionDate { get; set; }

    public DateTime RegisteredAt { get; set; }
}
