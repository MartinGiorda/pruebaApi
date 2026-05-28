using System.ComponentModel.DataAnnotations;

namespace pruebaApi.Models;

public class Animal
{
    public int Id { get; set; }

    [Required]
    [MaxLength(60)]
    public string Species { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Breed { get; set; } = string.Empty;

    [Range(0, 100)]
    public int Age { get; set; }

    [Required]
    [MaxLength(20)]
    public string Sex { get; set; } = string.Empty;

    public int? OwnerId { get; set; }
    public Owner? Owner { get; set; }

    public ICollection<Attention> Attentions { get; set; } = new List<Attention>();
}
